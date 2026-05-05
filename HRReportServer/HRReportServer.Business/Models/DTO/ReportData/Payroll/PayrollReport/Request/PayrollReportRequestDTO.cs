using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

public class PayrollReportRequestDTO : BasicPayrollRequestDTO
{
    [Required]
    [MaxLength(10)]
    [DefaultValue("PT10")]
    public string PayType { get; set; }

    [Required]
    [MaxLength(5)]
    public string Bank { get; set; }
}