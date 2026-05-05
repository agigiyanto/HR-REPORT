using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface IAbsenteeismReportService
{
    Task<IEnumerable<AbsenteeismReportDTO>> GetAbsenteeismReportByParamAsync(AbsenteeismRepRequestDTO absentRepDTO);
    Task<IEnumerable<AbsenteeismReportEmpDTO>> GetAbsenteeismReportEmpByParamAsync(AbsenteeismRepEmpRequestDTO absentRepEmpDTO);
    Task<XLWorkbook> AbsenteeismReportExportExcelAsync(XLWorkbook workbook, AbsenteeismRepFileRequestDTO absentRepDTO);
    Task<XLWorkbook> AbsenteeismReportEmpExportExcelAsync(XLWorkbook workbook, AbsenteeismRepEmpFileRequestDTO absentRepEmpDTO);
}