using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISalaryByDeptService
{
    Task<IEnumerable<SalaryByDeptDTO>> GetSalaryDeptByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByDeptDTO>> MapSalaryDeptByParamAsync(SalaryByDeptFileRequestDTO salByDeptReqDTO, string bankCode);
    Task<XLWorkbook> SalaryDeptExportExcelAsync(XLWorkbook workbook, SalaryByDeptFileRequestDTO salByDeptReqDTO, string bankName);
}