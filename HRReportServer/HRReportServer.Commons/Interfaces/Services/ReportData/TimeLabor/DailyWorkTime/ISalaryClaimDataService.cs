using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

public interface ISalaryClaimDataService
{
    Task<IEnumerable<SalaryClaimDataDTO>> GetSalaryClaimDataByParamAsync(SalaryClaimDataRequestDTO salClaReqDTO);
    Task<ValidationDTO> SaveSalaryClaimDataAsync(SalaryClaimDataEntryDTO salClaimDTO);
    Task<XLWorkbook> SalaryClaimDataExportExcelAsync(XLWorkbook workbook, SalaryClaimDataFileRequestDTO salClaReqDTO);
}