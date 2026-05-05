using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;
using HRReportServer.Business.Models.Entity.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;

public interface IHRISLoginStatusRepository
{
    Task<IEnumerable<HRISLoginHistoryDP>> GetHRISLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO);
    Task<IEnumerable<HRISNonLoginHistoryDP>> GetHRISNonLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO);
    Task<IEnumerable<HRISNeverLoggedInDP>> GetHRISNeverLoggedInByParamAsync(HRISNeverLoggedInRequestDTO neverLogReqDTO);
}