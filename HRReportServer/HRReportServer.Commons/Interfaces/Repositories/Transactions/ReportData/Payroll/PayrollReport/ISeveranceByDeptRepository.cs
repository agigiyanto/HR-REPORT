using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISeveranceByDeptRepository
{
    Task<IEnumerable<SeveranceByDeptDP>> GetSeveranceDeptByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByDeptDP>> GetSeveranceDeptTotByParamAsync(SeveranceRequestDTO sevReportReqDTO);
}