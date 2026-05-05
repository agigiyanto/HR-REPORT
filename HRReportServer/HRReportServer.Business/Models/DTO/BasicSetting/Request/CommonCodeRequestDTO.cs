using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.BasicSetting.Request;

public class CommonCodeRequestDTO
{
    [Required]
    [MaxLength(20)]
    [DefaultValue("")]
    public string ClassCd { get; set; }
}