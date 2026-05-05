using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

public class PunchTypeSkipDP
{
    public DateTime Tl_Date { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(50)]
    public string Dept_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    [MaxLength(20)]
    public string Hr_Status { get; set; }

    [MaxLength(10)]
    public string Work_Status { get; set; }

    [MaxLength(30)]
    public string Shift_ID { get; set; }

    [MaxLength(10)]
    public string Punch_Status { get; set; }

    [MaxLength(40)]
    public string Punch_Type { get; set; }

    [MaxLength(8)]
    public string Punch_Time { get; set; }

    [MaxLength(8)]
    public string Sched_Begin_Time { get; set; }

    [MaxLength(8)]
    public string Begin_Time { get; set; }

    [MaxLength(30)]
    public string Begin_Time_Src { get; set; }

    [MaxLength(8)]
    public string Sched_End_Time { get; set; }

    [MaxLength(8)]
    public string End_Time { get; set; }

    [MaxLength(30)]
    public string End_Time_Src { get; set; }
}