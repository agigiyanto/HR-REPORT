using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface ISalaryClaimRecapService
{
    Task<IEnumerable<SalaryClaimRecapDTO>> GetSalaryClaimRecapByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO);
    Task<IEnumerable<SalaryClaimRecapTotDTO>> GetSalaryClaimRecapTotByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO);
    Task<XLWorkbook> SalaryClaimRecapExportExcelAsync(XLWorkbook workbook, SalaryClaimRecapFileRequestDTO salClaReqDTO);
}