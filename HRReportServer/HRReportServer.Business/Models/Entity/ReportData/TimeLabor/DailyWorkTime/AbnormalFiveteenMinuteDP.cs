using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

public class AbnormalFiveteenMinuteDP
{
    public DateTime Tl_Date { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(30)]
    public string Punch_Type { get; set; }

    [MaxLength(30)]
    public string Err_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    [MaxLength(30)]
    public string Pay_Status { get; set; }

    [MaxLength(8)]
    public string Sched_Time { get; set; }

    [MaxLength(8)]
    public string Punch_Time { get; set; }

    [MaxLength(8)]
    public string Diff_Minute { get; set; }

    [MaxLength(8)]
    public string Clause_Minute { get; set; }

    [MaxLength(8)]
    public string Eval_Minute { get; set; }

    [MaxLength(30)]
    public string Shift_ID { get; set; }

    [MaxLength(50)]
    public string Shift_Name { get; set; }
}