using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

public interface IAbsentNoReasonService
{
     Task<IEnumerable<AbsentNoReasonDTO>> GetAbsentNoReasonCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO);
}