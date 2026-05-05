using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismReport;

public class AbsenteeismReportDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }
    
    [MaxLength(100)]
    public string Work_Status_Nm { get; set; }

    public int? Male { get; set; }

    public int? Female { get; set; }
    
    public int? TotGender { get; set; }

    public int? Pagi { get; set; }

    public int? Shift1 { get; set; }

    public int? Shift2 { get; set; }

    public int? Shift3 { get; set; }

    public int? Malam { get; set; }

    public int? TotShift { get; set; }
}