using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class AbsentNoReasonRepository : IAbsentNoReasonRepository
{
    private readonly HRReportDapper _contextDp;

    public AbsentNoReasonRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<AbsentNoReasonDP>> GetAbsentNoReasonCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", periodReqDTO.ServiceID);
            param.Add("@BranchID", periodReqDTO.BranchID);
            param.Add("@PunchDate1", periodReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", periodReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_ABSENT_STATUS_NO_REASON";
            return await conn.QueryAsync<AbsentNoReasonDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }
}