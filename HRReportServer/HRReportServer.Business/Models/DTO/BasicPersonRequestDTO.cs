using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO;

public class BasicPersonRequestDTO
{
    [Required]
    [MaxLength(5)]
    [DefaultValue("PT")]
    public string ServiceID { get; set; }

    [Required]
    [DefaultValue(1)]
    public int BranchID { get; set; }

    //[Required]
    [MaxLength(50)]
    [DefaultValue("")]
    public string PersonID { get; set; }
}