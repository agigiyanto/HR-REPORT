using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;

public class HRISNonLoginHistoryDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public DateTime Action_Dt { get; set; }
    public string UserID { get; set; }
    public string UserNm { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
}