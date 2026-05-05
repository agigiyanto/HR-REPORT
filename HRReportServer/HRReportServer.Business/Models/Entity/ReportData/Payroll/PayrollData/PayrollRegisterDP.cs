using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollData;

public class PayrollRegisterDP
{

    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(6)]
    public string Payym { get; set; }

    [MaxLength(4)]
    public string PayType { get; set; }

    [MaxLength(2)]
    public string PayVer { get; set; }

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

    [MaxLength(20)]
    public string Costct { get; set; }

    [MaxLength(50)]
    public string Costct_Nm { get; set; }

    [MaxLength(10)]
    public string Gender { get; set; }

    [MaxLength(50)]
    public string Job_Post_Nm { get; set; }

    [MaxLength(200)]
    public string Job_Code_Nm { get; set; }

    [MaxLength(200)]
    public string Emp_Type_Nm { get; set; }

    public DateTime GrpHireDate { get; set; }

    public DateTime HireDate { get; set; }

    public DateTime RetireDate { get; set; }

    [MaxLength(50)]
    public string Hr_Status_Nm { get; set; }

    [MaxLength(50)]
    public string Hr_Type_Nm { get; set; }

    [MaxLength(30)]
    public string IE_Pph_Flag { get; set; }

    [MaxLength(30)]
    public string Pay_Grp_Nm { get; set; }

    [MaxLength(30)]
    public string Sal_Plan_Nm { get; set; }

    [MaxLength(10)]
    public string Tax_Status_Nm { get; set; }

    [MaxLength(50)]
    public string NID { get; set; }

    [MaxLength(30)]
    public string Bank_Nm { get; set; }

    [MaxLength(30)]
    public string Bank_Acc_No { get; set; }

    public decimal? Base1_Amt { get; set; }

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

    public decimal? Cost_Save_Incen { get; set; }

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
    
    public decimal? Ann_Tax_Adjust { get; set; }

    public decimal? Month_Days { get; set; }

    public decimal? Job_Days { get; set; }

    public decimal? Job_Days_Act { get; set; }

    public decimal? Holidays { get; set; }

    public decimal? Nor_Shift_Days { get; set; }

    public decimal? Shift1_Days { get; set; }

    public decimal? Shift2_Days { get; set; }

    public decimal? Shift3_Days { get; set; }

    public decimal? Shift2_Days_All { get; set; }

    public decimal? Shift3_Days_All { get; set; }

    public decimal? Paid_Abs_Days { get; set; }

    public decimal? Unpaid_Abs_Days { get; set; }

    public decimal? Late_No_Permit { get; set; }

    public decimal? Late_Permit_Over { get; set; }

    public decimal? Without_Leave_Days { get; set; }

    public decimal? Real_Abs_Days { get; set; }

    public decimal? Alternative_Days { get; set; }

    public decimal? Bic_Ded_Days { get; set; }

    public decimal? Alw_Ded_Days { get; set; }

    public decimal? Att_Ded_Days { get; set; }

    public decimal? Weekdays_Out { get; set; }

    public decimal? Long_Sick_Seq { get; set; }

    public decimal? Legal_Days { get; set; }

    public decimal? OT150_Hrs { get; set; }

    public decimal? OT200_Hrs { get; set; }

    public decimal? OT200_Hol { get; set; }

    public decimal? OT300_Hrs { get; set; }

    public decimal? OT400_Hrs { get; set; }

    public decimal? OTtot_Hrs { get; set; }

    public decimal? Late_Hrs  { get; set; }

    public decimal? Go_Out_Hrs { get; set; }

    public decimal? Early_Hrs { get; set; }

    public decimal? Used_Annual_Days { get; set; }

    public decimal? Man_Hrs { get; set; }

    public int? Dtp_Flag { get; set; }
}