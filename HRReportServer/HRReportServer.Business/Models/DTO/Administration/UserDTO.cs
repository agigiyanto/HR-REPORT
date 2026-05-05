using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.Administration;

public class UserDTO : BaseEntity
{
    [JsonIgnore]
    public int Person_ID { get; set; }
    public int Branch_ID { get; set; }
    public string User_ID { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Emp_ID { get; set; }
    public char Eff_Status { get; set; }
    public char ChgPassword { get; set; }
    public char Del_Flag { get; set; }
}