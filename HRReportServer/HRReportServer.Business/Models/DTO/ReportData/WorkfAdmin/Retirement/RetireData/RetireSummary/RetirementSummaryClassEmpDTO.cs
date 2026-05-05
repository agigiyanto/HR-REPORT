using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

public class RetirementSummaryClassEmpDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public DateTime Retire_Dt { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
    public string Retire_Rsn { get; set; }
    public string Retire_Rsn_Nm { get; set; }
}