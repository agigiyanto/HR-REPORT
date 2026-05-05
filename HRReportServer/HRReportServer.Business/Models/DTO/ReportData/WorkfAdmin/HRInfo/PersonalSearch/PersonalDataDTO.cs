using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalDataDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Org_Cnct { get; set; }
    public string Job_Post_Nm { get; set; }
    public DateTime HireDate { get; set; }
    public int Work_Year { get; set; }
    public int Work_Month { get; set; }
    public int Work_Day { get; set; }
    public string Action_Cd { get; set; }
    public string Action_Nm { get; set; }
    public DateTime Discip_Dt { get; set; }
    public DateTime Clear_Dt { get; set; }
    public int IsExprncOk { get; set; }
    public int IsSuspend { get; set; }
}