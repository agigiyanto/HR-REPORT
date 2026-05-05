using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public interface IAbsentNoReasonRepository
{
    Task<IEnumerable<AbsentNoReasonDP>> GetAbsentNoReasonCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}