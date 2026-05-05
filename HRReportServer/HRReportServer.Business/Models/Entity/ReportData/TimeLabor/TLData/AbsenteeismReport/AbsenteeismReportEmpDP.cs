using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismReport;

public class AbsenteeismReportEmpDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    public DateTime Tl_Date { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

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

    [MaxLength(10)]
    public string Gender { get; set; }
    
    [MaxLength(50)]
    public string Job_Post_Nm { get; set; }

    [MaxLength(30)]
    public string Sched_ID { get; set; }

    [MaxLength(10)]
    public string Rotation_ID { get; set; }

    [MaxLength(30)]
    public string Shift_ID { get; set; }

    [MaxLength(50)]
    public string Shift_Name { get; set; }

    [MaxLength(30)]
    public string Shift_Cd { get; set; }

    [MaxLength(10)]
    public string Work_Status { get; set; }

    [MaxLength(100)]
    public string Work_Status_Nm { get; set; }

    [MaxLength(1)]
    public string Closed_Flag { get; set; }
}