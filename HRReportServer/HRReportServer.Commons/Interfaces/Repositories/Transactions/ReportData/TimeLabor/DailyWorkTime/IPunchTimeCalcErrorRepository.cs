using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public interface IPunchTimeCalcErrorRepository
{
    Task<IEnumerable<PunchTypeErrorDP>> GetPunchTypeErrorCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<PunchTypeSkipDP>> GetPunchTypeSkipCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<PunchTimeNotCompDP>> GetPunchTimeNotCompCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}