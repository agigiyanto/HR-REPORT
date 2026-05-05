using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public interface ISeveranceByCostctRepository
{
    Task<IEnumerable<SeveranceByCostctDP>> GetSeveranceCostctByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByCostctDP>> GetSeveranceCostctTotByParamAsync(SeveranceRequestDTO sevReportReqDTO);
}