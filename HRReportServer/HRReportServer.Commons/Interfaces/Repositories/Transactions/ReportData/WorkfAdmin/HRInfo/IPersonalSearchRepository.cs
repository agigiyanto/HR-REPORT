using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;

public interface IPersonalSearchRepository
{
    Task<IEnumerable<PersonalDataDP>> GetPersonalDataByParamAsync(PersonalDataRequestDTO personalReqDTO);
    Task<IEnumerable<PersonalDataPhtDP>> GetPersonalDataPhtByParamAsync(PersonalDataPhtRequestDTO personalReqDTO);
    Task<IEnumerable<PersonalSearchDP>> GetPersonalSearchByParamAsync(PersonalSearchRequestDTO personalReqDTO);
}