using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.BasicSetting;

public class CommonCodeDTO : DetailEntity
{
    [JsonIgnore]
    public int Common_ID { get; set; }
    public int Line_ID { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
    public string? Rel_Code { get; set; }
    public string? Attr01 { get; set; }
    public string? Attr02 { get; set; }
    public string? Attr03 { get; set; }
    public string? Attr04 { get; set; }
    public string? Attr05 { get; set; }
    public int Sort { get; set; }
    public string? Remark { get; set; }
}