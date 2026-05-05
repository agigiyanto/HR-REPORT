using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.HRInfo;

public interface IPersonalSearchService
{
    Task<IEnumerable<PersonalDataDTO>> GetPersonalDataByParamAsync(PersonalDataRequestDTO personalReqDTO);
    Task<IEnumerable<PersonalDataPhtDTO>> GetPersonalDataPhtByParamAsync(PersonalDataPhtRequestDTO personalReqDTO);
    Task<IEnumerable<PersonalSearchDTO>> GetPersonalSearchByParamAsync(PersonalSearchRequestDTO personalReqDTO);
    Task<XLWorkbook> PersonalSearchExportExcelAsync(XLWorkbook workbook, PersonalSearchFileRequestDTO personalReqDTO);
}