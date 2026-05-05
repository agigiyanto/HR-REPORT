using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.OTSummaryReport;

public class OTSummaryReportEmpDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(7)]
    public string Payym { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(50)]
    public string Dept_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    [MaxLength(50)]
    public string Hr_Status_Nm { get; set; }

    public decimal? Basic_OT { get; set; }

    public decimal? Exp_OT150_Hrs { get; set; }

    public decimal? Exp_OT150_Amt { get; set; }

    public decimal? Exp_OT200_Hrs { get; set; }

    public decimal? Exp_OT200_Amt { get; set; }

    public decimal? Exp_OT300_Hrs { get; set; }

    public decimal? Exp_OT300_Amt { get; set; }

    public decimal? Exp_OT400_Hrs { get; set; }

    public decimal? Exp_OT400_Amt { get; set; }

    public decimal? Exp_OTTot_Hrs { get; set; }

    public decimal? Exp_OTTot_Amt { get; set; }

    public decimal? Act_OT150_Hrs { get; set; }

    public decimal? Act_OT150_Amt { get; set; }

    public decimal? Act_OT200_Hrs { get; set; }

    public decimal? Act_OT200_Amt { get; set; }

    public decimal? Act_OT300_Hrs { get; set; }

    public decimal? Act_OT300_Amt { get; set; }

    public decimal? Act_OT400_Hrs { get; set; }

    public decimal? Act_OT400_Amt { get; set; }

    public decimal? Act_OTTot_Hrs { get; set; }

    public decimal? Act_OTTot_Amt { get; set; }

    public int? Diff_OT_150_Hrs { get; set; }
    
    public int? Diff_OT_200_Hrs { get; set; }

    public int? Diff_OT_300_Hrs { get; set; }

    public int? Diff_OT_400_Hrs { get; set; }

    public int? Diff_OT_150_Amt { get; set; }
    
    public int? Diff_OT_200_Amt { get; set; }

    public int? Diff_OT_300_Amt { get; set; }

    public int? Diff_OT_400_Amt { get; set; }
}