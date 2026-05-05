using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Services.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HRReportServer.Services.Services;

public class JWTManager : IJWTManager
{
    private readonly IConfiguration _config;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expiryMinutes;

    public JWTManager(IConfiguration config)
    {
        _config = config;
        _secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
            ?? _config["JWT:Key"];
        _issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
            ?? _config["JWT:Issuer"];
        _audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
            ?? _config["JWT:Audience"];
        
        if (!int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES"), out _expiryMinutes))
            _expiryMinutes = int.Parse(_config["JWT:RefreshTokenEndDateDuration"] ?? "60");
    }

    public UserTokenDTO GenerateJwtToken(AuthenticateUserDTO userDTO)
    {
        var tokenInstance = new UserTokenDTO();
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey); //_config["JWT:Key"]

        var nowUtc = DateTime.Now; //DateTime.UtcNow;
        _ = int.TryParse(_expiryMinutes.ToString(), out int expMinute); //_config["JWT:RefreshTokenEndDateDuration"]
        var expirationDuration = TimeSpan.FromMinutes(expMinute);
        var expirationUtc = nowUtc.Add(expirationDuration);

        tokenInstance.Expiration = expirationUtc;
        var tokenDescriptor = new SecurityTokenDescriptor()
        {
            Issuer = _issuer, //_config["JWT:Issuer"],
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("id", userDTO.Person_ID.ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(nowUtc).ToString(), ClaimValueTypes.Integer64),
                new Claim(JwtRegisteredClaimNames.Exp, EpochTime.GetIntDate(expirationUtc).ToString(), ClaimValueTypes.Integer64),
                new Claim(JwtRegisteredClaimNames.Iss, _issuer), //_config["JWT:Issuer"]
                new Claim(JwtRegisteredClaimNames.Aud, _audience), //_config["JWT:Audience"]
                new Claim(ClaimTypes.NameIdentifier, userDTO.User_ID),
                new Claim("branch", userDTO.Branch_Code)
            }),
            Expires = expirationUtc, //DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature
            )
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        tokenInstance.AccessToken = tokenHandler.WriteToken(token);
        tokenInstance.RefreshToken = CreateRefreshToken();
        return tokenInstance;
    }

    public string CreateRefreshToken()
    {
        byte[] number = new byte[32];
        using (RandomNumberGenerator random = RandomNumberGenerator.Create())
        {
            random.GetBytes(number);
            return Convert.ToBase64String(number);
        }
    }
}