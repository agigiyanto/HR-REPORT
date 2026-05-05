using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismSummary;

public class AbsenteeismSummaryAcmDtDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    public DateTime Tl_Date { get; set; }

    [MaxLength(30)]
    public string Shift_ID { get; set; }

    [MaxLength(50)]
    public string Shift_Name { get; set; }

    [MaxLength(30)]
    public string Shift_Cd { get; set; }

    [MaxLength(10)]
    public string Work_Status { get; set; }

    [MaxLength(100)]
    public string Work_Status_Nm { get; set; }

    [MaxLength(1)]
    public string Closed_Flag { get; set; }

    [MaxLength(12)]
    public string Begin_Time { get; set; }

    [MaxLength(12)]
    public string End_Time { get; set; }

    [MaxLength(8)]
    public string Late_Time { get; set; }

    [MaxLength(8)]
    public string Early_Time { get; set; }
}