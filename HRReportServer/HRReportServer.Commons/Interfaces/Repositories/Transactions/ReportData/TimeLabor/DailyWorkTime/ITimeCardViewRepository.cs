using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public interface ITimeCardViewRepository
{
    Task<IEnumerable<SchedNotFoundDP>> GetSchedNotFoundCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<SchedBeginSameEndTimeDP>> GetSchedBeginSameEndTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
    Task<IEnumerable<SchedEndSameBeginTimeDP>> GetSchedEndSameBeginTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}