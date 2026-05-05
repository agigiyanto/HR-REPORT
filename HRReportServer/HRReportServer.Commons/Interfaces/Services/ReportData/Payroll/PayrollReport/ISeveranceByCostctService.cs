using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISeveranceByCostctService
{
    Task<IEnumerable<SeveranceByCostctDTO>> GetSeveranceCostctByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByCostctDTO>> MapSeveranceCostctByParamAsync(SeveranceByCostctFileRequestDTO sevByCostctReqDTO, string bankCode);
    Task<XLWorkbook> SeveranceCostctExportExcelAsync(XLWorkbook workbook, SeveranceByCostctFileRequestDTO sevByCostctReqDTO, string bankName);
}