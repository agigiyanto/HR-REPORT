using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary;

public class AbsenteeismSummaryAcmDtDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public DateTime Tl_Date { get; set; }
    public string Shift_ID { get; set; }
    public string Shift_Name { get; set; }
    public string Shift_Cd { get; set; }
    public string Work_Status { get; set; }
    public string Work_Status_Nm { get; set; }
    public string Closed_Flag { get; set; }
    public string Begin_Time { get; set; }
    public string End_Time { get; set; }
    public string Late_Time { get; set; }
    public string Early_Time { get; set; }
}