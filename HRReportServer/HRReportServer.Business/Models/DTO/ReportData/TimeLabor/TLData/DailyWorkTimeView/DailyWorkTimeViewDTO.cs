using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView;

public class DailyWorkTimeViewDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public DateTime Tl_Date { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
    public string Sched_ID { get; set; }
    public string Rotation_ID { get; set; }
    public string Shift_ID { get; set; }
    public string Shift_Name { get; set; }
    public string Shift_Cd { get; set; }
    public string Shift_Type { get; set; }
    public decimal? Offset_Min { get; set; }
    public string Work_Status { get; set; }
    public string Work_Status_Nm { get; set; }
    public string Closed_Flag { get; set; }
    public string Sched_Begin_Time { get; set; }
    public string Begin_Time { get; set; }
    public string Begin_Status { get; set; }
    public string Sched_End_Time { get; set; }
    public string End_Time { get; set; }
    public string End_Status { get; set; }
    public decimal? Week_Base { get; set; }
    public decimal? Week_OT { get; set; }
    public decimal? Exp_OT { get; set; }
    public decimal? Nor_OT_15 { get; set; }
    public decimal? Nor_OT_20 { get; set; }
    public decimal? Hol_OT_20 { get; set; }
    public decimal? Hol_OT_30 { get; set; }
    public decimal? Hol_OT_40 { get; set; }
    public string Late_Time { get; set; }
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
    public string Ps { get; set; }
    public string Abs_Take_Nm { get; set; }
    public string Absent_Reason { get; set; }
	public bool IsSC { get; set; }
    /*public string Wage_Type { get; set; }
    public DateTime? Replace_Date { get; set; }
    public int? Tree_Node_No { get; set; }
    public int? Job_Post_Sort { get; set; }*/
}