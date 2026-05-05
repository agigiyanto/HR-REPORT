using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;

public class OTSummaryReportEmpRequestDTO : BasicPeriodRequestDTO
{
    [Required]
    [MaxLength(50)]
    [DefaultValue("")]
    public string PersonID { get; set; }

    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; }

    [MaxLength(6)]
    public string EmpNo { get; set; }
}