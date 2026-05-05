using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;

public class AbsenteeismSumRequestDTO : BasicPeriodRequestDTO
{
    [Required]
    [MaxLength(50)]
    [DefaultValue("")]
    public string PersonID { get; set; }

    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }

    [MaxLength(100)]
    [DefaultValue("")]
    public string Absent { get; set; }

    public int AbsCnt1 { get; set; }

    public int AbsCnt2 { get; set; }
    
    public int IsUp { get; set; }
}