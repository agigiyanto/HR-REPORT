using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport;

public class OTSummaryReportEmpDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string Payym { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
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