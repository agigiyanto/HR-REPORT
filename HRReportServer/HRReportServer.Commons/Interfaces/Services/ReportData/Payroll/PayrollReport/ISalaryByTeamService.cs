using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISalaryByTeamService
{
    Task<IEnumerable<SalaryByTeamDTO>> GetSalaryTeamByParamAsync(PayrollReportRequestDTO payReportReqDTO);
    Task<IEnumerable<SalaryByTeamDTO>> MapSalaryTeamByParamAsync(SalaryByTeamFileRequestDTO salByTeamReqDTO, string bankCode);
    Task<XLWorkbook> SalaryTeamExportExcelAsync(XLWorkbook workbook, SalaryByTeamFileRequestDTO salByTeamReqDTO, string bankName);
}