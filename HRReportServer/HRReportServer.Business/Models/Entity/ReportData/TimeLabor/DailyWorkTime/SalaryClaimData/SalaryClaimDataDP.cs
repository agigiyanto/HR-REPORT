using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;

public class SalaryClaimDataDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(100)]
    public string SC_Period { get; set; }

    public DateTime SC_Date { get; set; }
    
    public DateTime Doc_Date { get; set; }

    [MaxLength(100)]
    public string SCType_Nm { get; set; }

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

    [MaxLength(50)]
    public string Hr_Status_Nm { get; set; }

    public decimal? Base1_Amt { get; set; }

    public decimal? Day_Cost { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string Description { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string Note { get; set; }

    public bool IsSuspend { get; set; }
}