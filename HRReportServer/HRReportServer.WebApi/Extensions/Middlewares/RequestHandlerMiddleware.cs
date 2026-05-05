using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text;
using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.Administration;
using HRReportServer.Services.Services.Interface;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace HRReportServer.WebApi.Extensions.Middlewares;

public class RequestHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestHandlerMiddleware> _logger;
    private readonly IConfiguration _config;
    private readonly string _secretKey;

    public RequestHandlerMiddleware(
        RequestDelegate next,
        ILogger<RequestHandlerMiddleware> logger,
        IConfiguration config)
    {
        _next = next;
        _logger = logger;
        _config = config;
        _secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
            ?? _config["JWT:Key"];
    }

    public async Task Invoke(HttpContext context, IUserService userService, IJWTManager jWTManager)
    {
        try
        {
            var token = context.Request.Headers["Authorization"]
            .FirstOrDefault()?.Split(" ").Last();

            if (token != null)
                AttachUserToContext(context, token, "User");

            //Continue down the Middleware pipeline
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Exception during executing {context}", context.Request.Path.Value);
            await handleExceptionASync(context, ex);
        }
    }

    public void AttachUserToContext(HttpContext context, string token = "", string itemName = "")
    {
        try
        {
            // attach user to context on successful jwt validation
            if (token.Length > 0)
            {
                var userObj = setAuthenticateUser(token);
                context.Items[itemName] = userObj;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error on token parsing : {ex}");
            throw;
        }
    }

    private AuthenticateUserDTO setAuthenticateUser(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey); //_config["JWT:Key"]

        tokenHandler.ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false,
            // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
            ClockSkew = TimeSpan.Zero
        }, out SecurityToken validatedToken);

        var jwtToken = (JwtSecurityToken)validatedToken;

        // extracting user information from claims
        var userObj = new AuthenticateUserDTO()
        {
            Person_ID = Convert.ToInt32(jwtToken.Claims.First(x => x.Type == "id").Value),
            User_ID = Convert.ToString(jwtToken.Claims.First(x => x.Type == "nameid").Value),
            Branch_Code = Convert.ToString(jwtToken.Claims.First(x => x.Type == "branch").Value)
        };

        return userObj;
    }

    private async Task handleExceptionASync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var errorMessage = new ErrorNotification()
        {
            Status = context.Response.StatusCode,
            Message = "Internal Server Error."
        };

        await context.Response.WriteAsync(JsonConvert.SerializeObject(errorMessage));
    }
}