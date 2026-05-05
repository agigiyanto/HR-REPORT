using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface IOTSummaryReportService
{
    Task<IEnumerable<OTSummaryReportEmpDTO>> GetOTSummaryReportEmpByParamAsync(OTSummaryReportEmpRequestDTO otSumEmpDTO);
    Task<IEnumerable<OTSummaryReportDeptDTO>> GetOTSummaryReportDeptByParamAsync(OTSummaryReportRequestDTO otSumRepDTO);
    Task<IEnumerable<OTSummaryReportOrgDTO>> GetOTSummaryReportOrgByParamAsync(OTSummaryReportRequestDTO otSumRepDTO);
    Task<XLWorkbook> OTSummaryReportEmpExportExcelAsync(XLWorkbook workbook, OTSummaryReportEmpFileRequestDTO otSumEmpDTO);
    Task<XLWorkbook> OTSummaryReportDeptExportExcelAsync(XLWorkbook workbook, OTSummaryReportDeptFileRequestDTO otSumDeptDTO);
    Task<XLWorkbook> OTSummaryReportOrgExportExcelAsync(XLWorkbook workbook, OTSummaryReportOrgFileRequestDTO otSumOrgDTO);
}