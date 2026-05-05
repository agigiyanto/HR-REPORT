using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;

public class PunchTypeSkipDTO
{
    [JsonIgnore]
    public DateTime Tl_Date { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Hr_Status { get; set; }
    public string Work_Status { get; set; }
    public string Shift_ID { get; set; }
    public string Punch_Status { get; set; }
    public string Punch_Type { get; set; }
    public string Punch_Time { get; set; }
    public string Sched_Begin_Time { get; set; }
    public string Begin_Time { get; set; }
    public string Begin_Time_Src { get; set; }
    public string Sched_End_Time { get; set; }
    public string End_Time { get; set; }
    public string End_Time_Src { get; set; }
}