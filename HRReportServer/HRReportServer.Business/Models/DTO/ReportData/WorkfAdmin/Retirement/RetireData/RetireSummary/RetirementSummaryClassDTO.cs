using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

public class RetirementSummaryClassDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string Retire_Rsn { get; set; }
    public string Retire_Rsn_Nm { get; set; }
    public decimal? Cnt { get; set; }
    public decimal? Man_Pwr { get; set; }
    public decimal? Ratio { get; set; }
    public DateTime Str_Retire_Dt { get; set; }
    public DateTime End_Retire_Dt { get; set; }
}