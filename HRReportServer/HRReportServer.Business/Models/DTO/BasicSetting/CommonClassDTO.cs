using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.BasicSetting;

public class CommonClassDTO : BaseEntity
{
    [JsonIgnore]
    public int Common_ID { get; set; }
    public string Class_Code { get; set; }
    public string Name { get; set; }
    public string? Remark { get; set; }
    public char Eff_Status { get; set; }
    public char Mod_Flag { get; set; }
    public char Del_Flag { get; set; }
}