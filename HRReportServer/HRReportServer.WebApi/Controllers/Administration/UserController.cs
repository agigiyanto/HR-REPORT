using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.Administration;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.Administration;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserService userService,
        ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost("signin")]
    public async Task<UserNotification> Signin([FromBody] AuthenticateRequestDTO requestDTO)
    {
        try
        {
            var user = await _userService.SigninAsync(requestDTO);

            if (user == null)
                return new UserNotification(false, StatusCodes.Status404NotFound, "Incorrect username and password", null);

            return new UserNotification(true, StatusCodes.Status200OK, "Success", user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during user application");
            return new UserNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("setuseraccesslog-entry")]
    public async Task<ResponseNotification> SaveUserAccessLog([FromBody] UserAccessLogEntryDTO userAccLog)
    {
        try
        {
            var userAccLogEntry = await _userService.SaveUserAccessLogAsync(userAccLog);

            if (userAccLogEntry.Code != 201)
                return new ResponseNotification(false, StatusCodes.Status500InternalServerError, "Server Error", null);

            return new ResponseNotification(true, StatusCodes.Status201Created, "Success", userAccLogEntry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during save user acces log");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}