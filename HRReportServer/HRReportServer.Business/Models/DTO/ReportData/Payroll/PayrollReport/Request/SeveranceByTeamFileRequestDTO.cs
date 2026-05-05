using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

public class SeveranceByTeamFileRequestDTO : BasicPayrollRequestDTO
{
    [Required]
    [MaxLength(50)]
    [DefaultValue("")]
    public string PersonID { get; set; }

    [Required]
    public int Bank { get; set; }

    public IEnumerable<SeveranceByTeamDTO>? DocumentFiles { get; set; }
}