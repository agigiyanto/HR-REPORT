using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

public interface ITimeCardViewService
{
    Task<IEnumerable<SchedNotFoundDTO>> GetSchedNotFoundCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<SchedBeginSameEndTimeDTO>> GetSchedBeginSameEndTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
    Task<IEnumerable<SchedEndSameBeginTimeDTO>> GetSchedEndSameBeginTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}