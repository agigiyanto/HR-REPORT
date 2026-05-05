using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

public class SeveranceByTeamDP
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

    public decimal? Severance_Pay { get; set; }

    public decimal? Long_Service_Pay { get; set; }

    public decimal? Compen_For_Losses { get; set; }

    public decimal? Annual_Leave { get; set; }

    public decimal? Shift_Allow { get; set; }

    public decimal? Other_Incen { get; set; }

    public decimal? Trans_Allow { get; set; }

    public decimal? Severance_Total { get; set; }

    public decimal? Remaining_Wages { get; set; }

    public decimal? OT150_Amt { get; set; }

    public decimal? OT200_Amt { get; set; }

    public decimal? OT300_Amt { get; set; }

    public decimal? OT400_Amt { get; set; }

    public decimal? Overtime_Total { get; set; }

    public decimal? Early_Ded { get; set; }

    public decimal? Borr_Leave_Amt { get; set; }

    public decimal? Wages_Amt { get; set; }

    public decimal? Total { get; set; }

    public decimal? BPJS_Health { get; set; }

    public decimal? BPJS_JP { get; set; }

    public decimal? PPH21_Severance { get; set; }

    public decimal? PPH21_Salary { get; set; }

    public decimal? Comp_Loan { get; set; }
    
    public decimal? Netto { get; set; }
}