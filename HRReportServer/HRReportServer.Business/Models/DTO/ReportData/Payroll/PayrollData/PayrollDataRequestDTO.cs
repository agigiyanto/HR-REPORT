using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;

public class PayrollDataRequestDTO : BasicPayrollRequestDTO
{
    [Required]
    [MaxLength(10)]
    [DefaultValue("PT10")]
    public string PayType { get; set; }

    [Required]
    [MaxLength(10)]
    [DefaultValue("0")]
    public string PayGroup { get; set; }

    [MaxLength(6)]
    public string EmpNo { get; set; }
}