using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.MasterData;

public class ButtonDTO : BaseEntity
{
    [JsonIgnore]
    public int Button_ID { get; set; }
    public string Button_Code { get; set; }
    public string Button_Name { get; set; }
    public string? Action_Url { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
    public int Sort { get; set; }
}