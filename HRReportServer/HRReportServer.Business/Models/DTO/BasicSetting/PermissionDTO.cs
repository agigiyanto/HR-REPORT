using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.BasicSetting;

public class PermissionDTO : BaseEntity
{
    [JsonIgnore]
    public int Perm_ID { get; set; }
    public int Branch_ID { get; set; }
    public string Perm_Code { get; set; }
    public string Perm_Name { get; set; }
    public string? Description { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
}