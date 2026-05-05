using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollData;

public interface IPayrollRegisterService
{
    Task<IEnumerable<PayrollRegisterDTO>> GetPayrollRegisterByParamAsync(PayrollDataRequestDTO payDataReqDTO);
    Task<XLWorkbook> PayrollRegisterExportExcelAsync(XLWorkbook workbook, PayrollRegisterFileRequestDTO payRegisReqDTO);
}