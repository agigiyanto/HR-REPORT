using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

public class DailyWorktimeViewELK
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    public double Tl_Daily_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    public DateTime Tl_Date { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

    [MaxLength(30)]
    public string Sched_ID { get; set; }

    [MaxLength(10)]
    public string Rotation_ID { get; set; }

    public string Shift_ID { get; set; }

    public string Org_Shift_ID { get; set; }

    public string Offset_Minute { get; set; }

    public string Day_Type { get; set; }

    public string Work_Status { get; set; }

    public string Closed_Flag { get; set; }

    public string Sched_Bgn_Time { get; set; }

    public string Bgn_Time { get; set; }

    public string App_Bgn_Time { get; set; }

    public string Bgn_Status { get; set; }

    public string Sched_End_Time { get; set; }

    public string End_Time { get; set; }

    public string App_End_Time { get; set; }

    public string End_Status { get; set; }

    public string OT_Bef_Req_Bgn_Time { get; set; }

    public string OT_Bef_Req_End_Time { get; set; }

    public string OT_Bef_Bgn_Time { get; set; }

    public string OT_Bef_End_Time { get; set; }

    public string OT_Bef_App_Bgn_Time { get; set; }

    public string OT_Bef_App_End_Time { get; set; }
    
    public string OT_Aft_Req_Bgn_Time { get; set; }

    public string OT_Aft_Req_End_Time { get; set; }

    public string OT_Aft_Bgn_Time { get; set; }

    public string OT_Aft_End_Time { get; set; }

    public string OT_Aft_App_Bgn_Time { get; set; }

    public string OT_Aft_App_End_Time { get; set; }

    public string Nor_Base_Hrs { get; set; }

    public string Nor_OT_Hrs { get; set; }

    public string Sun_Wrk_Hrs { get; set; }

    public string Alt_Wrk_Hrs { get; set; }

    public string Hol_Wrk_Hrs { get; set; }

    public string Late_Hrs { get; set; }

    public string Early_Hrs { get; set; }

    public string GoOut_Hrs { get; set; }

    public string Paid_Hrs { get; set; }

    public string UnPaid_HRS { get; set; }

    public string Nor_Hrs { get; set; }

    public string Sht1_Hrs { get; set; }

    public string Sht2_Hrs { get; set; }

    public string Sht3_Hrs { get; set; }

    public string OT_01 { get; set; }

    public string OT_02 { get; set; }

    public string OT_03 { get; set; }

    public string OT_04 { get; set; }

    public string OT_05 { get; set; }

    public string Worker5D { get; set; }

    public string Payroll_Status { get; set; }

    public string Meal_Cnt { get; set; }

    public string Driver { get; set; }

    public string Early_Min { get; set; }

    public string Abs_Take_Concat { get; set; }

    public string Abs_Take_Nm { get; set; }

    public string Tl_Ab_Rs_ID { get; set; }

    public string Tl_Ab_Rs_ID_Nm { get; set; }

    public string Wage_Type { get; set; }

    public string IrRegular_Yn { get; set; }

    public string Replace_Dt { get; set; }

    public string Dept { get; set; }

    public string JobCd { get; set; }

    public string SalPlan { get; set; }

    public string Supp_Dept { get; set; }

    public string Supp_JobCd { get; set; }

    public string Gr_Class { get; set; }

    public string Bgn_Time_Src { get; set; }

    public string End_Time_Src { get; set; }

    public string Message_Data { get; set; }

    public string Add_Person_ID { get; set; }

    public string Add_DTTM { get; set; }

    public string Upd_Person_ID { get; set; }

    public string Upd_DTTM { get; set; }
}