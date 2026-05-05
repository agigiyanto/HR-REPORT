using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISalaryByCostctService
{
    Task<IEnumerable<SalaryByCostctDTO>> GetSalaryCostctByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByCostctDTO>> MapSalaryCostctByParamAsync(SalaryByCostctFileRequestDTO salByCostctReqDTO, string bankCode);
    Task<XLWorkbook> SalaryCostctExportExcelAsync(XLWorkbook workbook, SalaryByCostctFileRequestDTO salByCostctReqDTO, string bankName);
}