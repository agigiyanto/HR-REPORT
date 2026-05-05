using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;

public class HRISNeverLoggedInRequestDTO : BasicPersonRequestDTO
{
    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }
}