using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

public interface IAbnormalPunchTimeService
{
    Task<IEnumerable<AbnormalFiveteenMinuteDTO>> GetAbnormalFiveteenMinuteCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
}