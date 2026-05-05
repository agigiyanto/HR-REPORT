using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

public class RetirementSummaryOrgDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public int? Cnt { get; set; }
    public DateTime Str_Retire_Dt { get; set; }
    public DateTime End_Retire_Dt { get; set; }
}