namespace HRReportServer.Business.Models.DTO.Administration;

public class UserTokenPermDTO
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public AuthenticateUserDTO User { get; set; }
    public DateTime Expiration { get; set; }
}