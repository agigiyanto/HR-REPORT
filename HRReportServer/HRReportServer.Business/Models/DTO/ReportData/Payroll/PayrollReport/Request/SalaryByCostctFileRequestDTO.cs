using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

public class SalaryByCostctFileRequestDTO : BasicPayrollRequestDTO
{
    [Required]
    [MaxLength(10)]
    [DefaultValue("PT10")]
    public string PayType { get; set; }

    [Required]
    public int Bank { get; set; }
    
    public IEnumerable<SalaryByCostctDTO>? DocumentFiles { get; set; }
}