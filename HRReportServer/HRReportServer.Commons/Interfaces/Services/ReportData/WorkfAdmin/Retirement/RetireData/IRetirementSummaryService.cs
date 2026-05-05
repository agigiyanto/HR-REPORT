using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.Retirement.RetireData;

public interface IRetirementSummaryService
{
    Task<IEnumerable<RetirementSummaryClassDTO>> GetRetirementSummaryClassByParamAsync(RetirementSumRequestDTO retireSumDTO);
    Task<IEnumerable<RetirementSummaryClassEmpDTO>> GetRetirementSummaryClassEmpByParamAsync(RetirementSumClassEmpRequestDTO retireSumDTO);
    Task<IEnumerable<RetirementSummaryOrgDTO>> GetRetirementSummaryOrgByParamAsync(RetirementSumOrgRequestDTO retireSumOrgDTO);
    Task<IEnumerable<RetirementSummaryOrgEmpDTO>> GetRetirementSummaryOrgEmpByParamAsync(RetirementSumOrgEmpRequestDTO retireSumOrgDTO);
    Task<XLWorkbook> RetirementSummaryClassExportExcelAsync(XLWorkbook workbook, RetirementSumClassFileRequestDTO retireSumClassDTO);
    Task<XLWorkbook> RetirementSummaryClassEmpExportExcelAsync(XLWorkbook workbook, RetirementSumClassEmpFileRequestDTO retireSumClassDTO);
    Task<XLWorkbook> RetirementSummaryOrgExportExcelAsync(XLWorkbook workbook, RetirementSumOrgFileRequestDTO retireSumOrgDTO);
    Task<XLWorkbook> RetirementSummaryOrgEmpExportExcelAsync(XLWorkbook workbook, RetirementSumOrgEmpFileRequestDTO retireSumOrgDTO);
    void RetirementSummaryClassExportExcel1Async(Stream stream, RetirementSumClassFileRequestDTO retireSumClassDTO);
}