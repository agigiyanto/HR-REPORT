using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISeveranceByTeamRepository
{
    Task<IEnumerable<SeveranceByTeamDP>> GetSeveranceTeamByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByTeamDP>> GetSeveranceTeamTotByParamAsync(SeveranceRequestDTO sevReportReqDTO);
}