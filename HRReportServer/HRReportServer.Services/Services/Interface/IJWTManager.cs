using HRReportServer.Business.Models.DTO.Administration;

namespace HRReportServer.Services.Services.Interface;

public interface IJWTManager
{
    UserTokenDTO GenerateJwtToken(AuthenticateUserDTO userDTO);
    string CreateRefreshToken();
}