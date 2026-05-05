using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport;

public class AbsenteeismReportDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string Work_Status_Nm { get; set; }
    public int? Male { get; set; }
    public int? Female { get; set; }
    public int? TotGender { get; set; }
    public int? Pagi { get; set; }
    public int? Shift1 { get; set; }
    public int? Shift2 { get; set; }
    public int? Shift3 { get; set; }
    public int? Malam { get; set; }
    public int? TotShift { get; set; }
}