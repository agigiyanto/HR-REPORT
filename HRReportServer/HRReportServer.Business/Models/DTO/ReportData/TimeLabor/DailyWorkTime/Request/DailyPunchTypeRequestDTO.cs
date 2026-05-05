using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;

public class DailyPunchTypeRequestDTO : BasicPeriodRequestDTO
{
    [Required]
    [MaxLength(10)]
    [DefaultValue("")]
    public string PunchType { get; set; }
}