using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.SalaryClaimRecap;

public class SalaryClaimRecapTotDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(100)]
    public string SC_Period { get; set; }

    [MaxLength(100)]
    public string SCType_Nm { get; set; }

    public int? DayCnt { get; set; }

    public decimal? Base1_Amt { get; set; }

    public decimal? Total_Amt { get; set; }
}