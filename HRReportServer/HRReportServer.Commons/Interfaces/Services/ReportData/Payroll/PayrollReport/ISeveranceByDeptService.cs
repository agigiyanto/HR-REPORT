using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISeveranceByDeptService
{
    Task<IEnumerable<SeveranceByDeptDTO>> GetSeveranceDeptByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByDeptDTO>> MapSeveranceDeptByParamAsync(SeveranceByDeptFileRequestDTO sevByDeptReqDTO, string bankCode);
    Task<XLWorkbook> SeveranceDeptExportExcelAsync(XLWorkbook workbook, SeveranceByDeptFileRequestDTO sevByDeptReqDTO, string bankName);
}