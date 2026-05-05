using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public interface IAbnormalPunchTimeRepository
{
    Task<IEnumerable<AbnormalFiveteenMinuteDP>> GetAbnormalFiveteenMinuteCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
}