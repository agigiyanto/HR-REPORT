using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.SystemMngt.SecurityMngt;

public interface IHRISLoginStatusService
{
    Task<IEnumerable<HRISLoginHistoryDTO>> GetHRISLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO);
    Task<IEnumerable<HRISNonLoginHistoryDTO>> GetHRISNonLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO);
    Task<IEnumerable<HRISNeverLoggedInDTO>> GetHRISNeverLoggedInByParamAsync(HRISNeverLoggedInRequestDTO neverLogReqDTO);
    Task<XLWorkbook> HRISLoginHistoryExportExcelAsync(XLWorkbook workbook, HRISLoginHistoryFileRequestDTO logHisReqDTO);
    Task<XLWorkbook> HRISNonLoginHistoryExportExcelAsync(XLWorkbook workbook, HRISNonLoginHistoryFileRequestDTO nonLogReqDTO);
     Task<XLWorkbook> HRISNeverLoggedInExportExcelAsync(XLWorkbook workbook, HRISNeverLoggedInFileRequestDTO neverLogReqDTO);
}