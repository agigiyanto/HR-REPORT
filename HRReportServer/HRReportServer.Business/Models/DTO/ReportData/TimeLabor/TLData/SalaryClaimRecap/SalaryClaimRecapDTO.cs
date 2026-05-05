using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;

public class SalaryClaimRecapDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string SC_Period { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
    public string Hr_Status_Nm { get; set; }
    public string SC_Date { get; set; }
    public int? DayCnt { get; set; }
    public decimal? Base1_Amt { get; set; }
    public decimal? Total_Amt { get; set; }
    public string SCType_Nm { get; set; }
    public string Description { get; set; }
    public string Note { get; set; }
}