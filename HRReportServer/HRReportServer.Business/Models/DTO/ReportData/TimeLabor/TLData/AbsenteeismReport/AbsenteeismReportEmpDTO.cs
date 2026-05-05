using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport;

public class AbsenteeismReportEmpDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public DateTime Tl_Date { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
    public string Sched_ID { get; set; }
    public string Rotation_ID { get; set; }
    public string Shift_ID { get; set; }
    public string Shift_Name { get; set; }
    public string Shift_Cd { get; set; }
    public string Work_Status { get; set; }
    public string Work_Status_Nm { get; set; }
    public string Closed_Flag { get; set; }
}