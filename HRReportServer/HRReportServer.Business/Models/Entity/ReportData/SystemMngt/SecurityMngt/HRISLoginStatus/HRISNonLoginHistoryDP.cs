using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;

public class HRISNonLoginHistoryDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    public DateTime Action_Dt { get; set; }

    [MaxLength(20)]
    public string UserID { get; set; }

    [MaxLength(100)]
    public string UserNm { get; set; }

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
}