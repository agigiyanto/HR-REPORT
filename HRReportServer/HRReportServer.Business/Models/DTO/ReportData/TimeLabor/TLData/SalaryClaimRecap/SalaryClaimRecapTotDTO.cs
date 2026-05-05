using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;

public class SalaryClaimRecapTotDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string SC_Period { get; set; }
    public string SCType_Nm { get; set; }
    public int? DayCnt { get; set; }
    public decimal? Base1_Amt { get; set; }
    public decimal? Total_Amt { get; set; }
}