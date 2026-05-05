using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISalaryByDeptRepository
{
    Task<IEnumerable<SalaryByDeptDP>> GetSalaryDeptByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByDeptDP>> GetSalaryDeptTotByParamAsync(PayrollReportRequestDTO payReportReqDTO);
}