using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.DailyWorkTimeView;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;

public interface IDailyWorkTimeViewRepository
{
    Task<IEnumerable<DailyWorkTimeViewDP>> GetDailyWorkTimeViewByParamAsync(DailyWorkTimeViewRequestDTO workTimeReqDTO);
}