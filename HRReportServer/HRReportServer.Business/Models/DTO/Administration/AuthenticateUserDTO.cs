using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.Administration;

public class AuthenticateUserDTO
{
    [JsonIgnore]
    public int Person_ID { get; set; }
    public string User_ID { get; set; }
    public string UserName { get; set; } 
    public int Branch_ID { get; set; }
    public string Branch_Code { get; set; }
    public string Branch_Name { get; set; }
    public char ChgPassword { get; set; }
}