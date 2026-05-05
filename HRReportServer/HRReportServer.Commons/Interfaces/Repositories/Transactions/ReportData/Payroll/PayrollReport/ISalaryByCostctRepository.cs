using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISalaryByCostctRepository
{
    Task<IEnumerable<SalaryByCostctDP>> GetSalaryCostctByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByCostctDP>> GetSalaryCostctTotByParamAsync(PayrollReportRequestDTO payReportReqDTO);
}