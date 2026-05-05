using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.BasicSetting;

public class MenuMngBtnDTO
{
    [JsonIgnore]
    public int Menu_ID { get; set; }
    public int Button_ID { get; set; }
    public string? Action_Url { get; set; }
    public char Del_Flag { get; set; }
}