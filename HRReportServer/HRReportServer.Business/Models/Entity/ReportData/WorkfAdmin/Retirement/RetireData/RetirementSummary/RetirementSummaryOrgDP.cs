using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

public class RetirementSummaryOrgDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    public int? Cnt { get; set; }

    public DateTime Str_Retire_Dt { get; set; }

    public DateTime End_Retire_Dt { get; set; }
}