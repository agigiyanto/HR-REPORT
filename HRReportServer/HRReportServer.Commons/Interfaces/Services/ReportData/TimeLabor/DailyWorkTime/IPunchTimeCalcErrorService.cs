using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

public interface IPunchTimeCalcErrorService
{
    Task<IEnumerable<PunchTypeErrorDTO>> GetPunchTypeErrorCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<PunchTypeSkipDTO>> GetPunchTypeSkipCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO);
    Task<IEnumerable<PunchTimeNotCompDTO>> GetPunchTimeNotCompCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}