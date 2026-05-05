using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface IAbsenteeismSummaryService
{
    Task<IEnumerable<AbsenteeismSummaryAcmDTO>> GetAbsenteeismSummaryAcmByParamAsync(AbsenteeismSumRequestDTO absentSumDTO);
    Task<IEnumerable<AbsenteeismSummaryAcmDtDTO>> GetAbsenteeismSummaryAcmDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO);
    Task<IEnumerable<AbsenteeismSummaryConDTO>> GetAbsenteeismSummaryConByParamAsync(AbsenteeismSumRequestDTO absentSumDTO);
    Task<IEnumerable<AbsenteeismSummaryConDtDTO>> GetAbsenteeismSummaryConDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO);
    Task<XLWorkbook> AbsenteeismSummaryAcmExportExcelAsync(XLWorkbook workbook, AbsenteeismSumAcmFileRequestDTO absentSumAcmDTO);
    Task<XLWorkbook> AbsenteeismSummaryAcmDtExportExcelAsync(XLWorkbook workbook, AbsenteeismSumAcmDtFileRequestDTO absentSumAcmDtDTO);
    Task<XLWorkbook> AbsenteeismSummaryConExportExcelAsync(XLWorkbook workbook, AbsenteeismSumConFileRequestDTO absentSumConDTO);
    Task<XLWorkbook> AbsenteeismSummaryConDtExportExcelAsync(XLWorkbook workbook, AbsenteeismSumConDtFileRequestDTO absentSumConDtDTO);
}