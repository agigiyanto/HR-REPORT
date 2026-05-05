using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.DailyWorkTimeView;

public class DailyWorkTimeViewDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    public DateTime Tl_Date { get; set; }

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

    [MaxLength(10)]
    public string Gender { get; set; }
    
    [MaxLength(50)]
    public string Job_Post_Nm { get; set; }

    [MaxLength(30)]
    public string Sched_ID { get; set; }

    [MaxLength(10)]
    public string Rotation_ID { get; set; }

    [MaxLength(30)]
    public string Shift_ID { get; set; }

    [MaxLength(50)]
    public string Shift_Name { get; set; }

    [MaxLength(30)]
    public string Shift_Cd { get; set; }

    [MaxLength(30)]
    public string Shift_Type { get; set; }

    public decimal? Offset_Min { get; set; }

    [MaxLength(10)]
    public string Work_Status { get; set; }

    [MaxLength(100)]
    public string Work_Status_Nm { get; set; }

    [MaxLength(1)]
    public string Closed_Flag { get; set; }

    [MaxLength(12)]
    public string Sched_Begin_Time { get; set; }

    [MaxLength(12)]
    public string Begin_Time { get; set; }

    [MaxLength(10)]
    public string Begin_Status { get; set; }

    [MaxLength(12)]
    public string Sched_End_Time { get; set; }

    [MaxLength(12)]
    public string End_Time { get; set; }

    [MaxLength(10)]
    public string End_Status { get; set; }

    public decimal? Week_Base { get; set; }

    public decimal? Week_OT { get; set; }

    public decimal? Exp_OT { get; set; }

    public decimal? Nor_OT_15 { get; set; }

    public decimal? Nor_OT_20 { get; set; }

    public decimal? Hol_OT_20 { get; set; }

    public decimal? Hol_OT_30 { get; set; }

    public decimal? Hol_OT_40 { get; set; }

    [MaxLength(8)]
    public string Late_Time { get; set; }

    [MaxLength(8)]
    public string Early_Time { get; set; }

    /*public decimal? Sunday { get; set; }

    public decimal? Alt { get; set; }

    public decimal? Holiday { get; set; }

    public decimal? Late { get; set; }

    public decimal? Early { get; set; }

    public decimal? Goout { get; set; }

    public decimal? Paid { get; set; }

    public decimal? Unpaid { get; set; }

    public decimal? NorShift { get; set; }

    public decimal? FirShift { get; set; }

    public decimal? SecShift { get; set; }

    public decimal? ThrdShift { get; set; }*/

    public decimal? Meal { get; set; }

    [MaxLength(10)]
    public string Ps { get; set; }

    [MaxLength(100)]
    public string Abs_Take_Nm { get; set; }

    [MaxLength(100)]
    public string Absent_Reason { get; set; }

	public bool IsSC { get; set; }
	
    /*[MaxLength(10)]
    public string Wage_Type { get; set; }

    public DateTime? Replace_Date { get; set; }

    public int? Tree_Node_No { get; set; }
    
    public int? Job_Post_Sort { get; set; }*/
}