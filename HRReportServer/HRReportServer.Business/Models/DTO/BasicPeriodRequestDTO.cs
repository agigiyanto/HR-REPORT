using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO;

public class BasicPeriodRequestDTO
{
    [Required]
    [MaxLength(5)]
    [DefaultValue("PT")]
    public string ServiceID { get; set; }

    [Required]
    [DefaultValue(1)]
    public int BranchID { get; set; }

    [Required]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime PunchDate1 { get; set; }

    [Required]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime PunchDate2 { get; set; }
}