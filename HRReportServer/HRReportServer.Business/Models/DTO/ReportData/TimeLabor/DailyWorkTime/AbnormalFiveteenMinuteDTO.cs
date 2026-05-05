using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;

public class AbnormalFiveteenMinuteDTO
{
    [JsonIgnore]
    public DateTime Tl_Date { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Punch_Type { get; set; }
    public string Err_Code { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Pay_Status { get; set; }
    public string Sched_Time { get; set; }
    public string Punch_Time { get; set; }
    public string Diff_Minute { get; set; }
    public string Clause_Minute { get; set; }
    public string Eval_Minute { get; set; }
    public string Shift_ID { get; set; }
    public string Shift_Name { get; set; }
}