using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;

public class DailyWorkTimeViewRequestDTO : BasicPeriodRequestDTO
{
    [Required]
    [MaxLength(50)]
    [DefaultValue("")]
    public string PersonID { get; set; }

    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }

    [MaxLength(6)]
    public string EmpNo { get; set; }

    [DefaultValue(false)]
    public bool IsSC { get; set; }
}