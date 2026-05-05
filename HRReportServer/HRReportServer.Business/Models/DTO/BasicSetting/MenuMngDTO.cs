using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.BasicSetting;

public class MenuMngDTO : BaseEntity
{
    [JsonIgnore]
    public int Menu_ID { get; set; }
    public int Parent_Menu_ID { get; set; }
    public string Menu_Type { get; set; }
    public string Menu_Name { get; set; }
    public string? Description { get; set; }
    public string? Relate_Image_Path { get; set; }
    public string? Relate_Image_Name { get; set; }
    public string? Program_Url { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
    public int Sort { get; set; }
}