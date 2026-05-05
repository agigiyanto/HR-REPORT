using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.Administration;

public class AuthenticateRequestDTO
{
    [Required]
    [StringLength(20)]
    [DefaultValue("ITADMIN")]
    public string User_ID { get; set; }

    [Required]
    [StringLength(100)]
    [DefaultValue("")]
    public string Password { get; set; }
}