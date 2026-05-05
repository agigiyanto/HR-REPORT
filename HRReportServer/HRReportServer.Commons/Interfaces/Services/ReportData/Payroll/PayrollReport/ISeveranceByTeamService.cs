using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

public interface ISeveranceByTeamService
{
    Task<IEnumerable<SeveranceByTeamDTO>> GetSeveranceTeamByParamAsync(SeveranceRequestDTO sevReportReqDTO);
    Task<IEnumerable<SeveranceByTeamDTO>> MapSeveranceTeamByParamAsync(SeveranceByTeamFileRequestDTO sevByTeamReqDTO, string bankCode);
    Task<XLWorkbook> SeveranceTeamExportExcelAsync(XLWorkbook workbook, SeveranceByTeamFileRequestDTO sevByTeamReqDTO, string bankName);
}