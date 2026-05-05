namespace HRReportServer.Business.Models.DTO.Administration;

public class UserTokenDTO
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime Expiration { get; set; }
}