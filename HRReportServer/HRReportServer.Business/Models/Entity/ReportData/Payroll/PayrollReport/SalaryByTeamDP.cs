using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

public class SalaryByTeamDP
{
    [MaxLength(50)]
    public string Dept_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    public int? Cnt { get; set; }

    public decimal? ErnTot_Amt { get; set; }

    public decimal? DedTot_Amt { get; set; }

    public decimal? Net_Amt { get; set; }

    public decimal? Basic_Sal { get; set; }
    
    public decimal? Tunj_Jab { get; set; }

    public decimal? House_Allow { get; set; }

    public decimal? Trans_Allow { get; set; }

    public decimal? Shift_Allow { get; set; }

    public decimal? OT150_Amt { get; set; }

    public decimal? OT200_Amt { get; set; }

    public decimal? OT300_Amt { get; set; }

    public decimal? OT400_Amt { get; set; }

    public decimal? Sal_Adj { get; set; }

    public decimal? Buss_Trip { get; set; }

    public decimal? Driver_Incen { get; set; }

    public decimal? Msrt_Incen { get; set; }

    public decimal? Lebaran_Incen { get; set; }

    public decimal? Other_Incen { get; set; }

    public decimal? Meal_Allow { get; set; }

    public decimal? Absn_Ded { get; set; }

    public decimal? Prop_Ded { get; set; }

    public decimal? Early_Ded { get; set; }

    public decimal? Sick_Ded { get; set; }

    public decimal? BPJS_JP_Comp { get; set; }
    
    public decimal? BPJS_JHT_Comp { get; set; }

    public decimal? BPJS_Health_Comp { get; set; }

    public decimal? BPJS_JKM_Comp { get; set; }

    public decimal? BPJS_JKK_Comp { get; set; }

    public decimal? Tax_Incm { get; set; }

    public decimal? BPJS_JP_Emp { get; set; }

    public decimal? BPJS_JHT_Emp { get; set; }

    public decimal? BPJS_Health_Emp { get; set; }

    public decimal? Union_Ded { get; set; }

    public decimal? Infaq_Ded { get; set; }

    public decimal? Mand_Coop { get; set; }

    public decimal? Comp_Loan { get; set; }
    
    public decimal? Dtp_Allow { get; set; }
}