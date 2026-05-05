using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalDataDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    [MaxLength(50)]
    public string Org_Cnct { get; set; }

    [MaxLength(50)]
    public string Job_Post_Nm { get; set; }

    public DateTime HireDate { get; set; }

    public int Work_Year { get; set; }

    public int Work_Month { get; set; }

    public int Work_Day { get; set; }

    [MaxLength(2)]
    public string Action_Cd { get; set; }

    [MaxLength(100)]
    public string Action_Nm { get; set; }

    public DateTime Discip_Dt { get; set; }
    
    public DateTime Clear_Dt { get; set; }

    public int IsExprncOk { get; set; }

    public int IsSuspend { get; set; }
}