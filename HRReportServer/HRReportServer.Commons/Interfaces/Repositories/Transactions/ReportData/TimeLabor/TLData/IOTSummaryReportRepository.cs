using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.OTSummaryReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;

public interface IOTSummaryReportRepository
{
    Task<IEnumerable<OTSummaryReportEmpDP>> GetOTSummaryReportEmpByParamAsync(OTSummaryReportEmpRequestDTO otSumEmpDTO);
    Task<IEnumerable<OTSummaryReportDeptDP>> GetOTSummaryReportDeptByParamAsync(OTSummaryReportRequestDTO otSumRepDTO);
    Task<IEnumerable<OTSummaryReportOrgDP>> GetOTSummaryReportOrgByParamAsync(OTSummaryReportRequestDTO otSumRepDTO);
}