using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISalaryByTeamRepository
{
    Task<IEnumerable<SalaryByTeamDP>> GetSalaryTeamByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByTeamDP>> GetSalaryTeamTotByParamAsync(PayrollReportRequestDTO payReportReqDTO);
}