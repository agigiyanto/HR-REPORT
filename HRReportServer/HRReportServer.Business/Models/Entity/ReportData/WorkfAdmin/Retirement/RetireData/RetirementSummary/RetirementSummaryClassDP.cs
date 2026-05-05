using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

public class RetirementSummaryClassDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(5)]
    public string Retire_Rsn { get; set; }

    [MaxLength(100)]
    public string Retire_Rsn_Nm { get; set; }

    public decimal? Cnt { get; set; }

    public decimal? Man_Pwr { get; set; }

    public decimal? Ratio { get; set; }

    public DateTime Str_Retire_Dt { get; set; }

    public DateTime End_Retire_Dt { get; set; }
}