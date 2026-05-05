using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class TimeCardViewRepository : ITimeCardViewRepository
{
    private readonly HRReportDapper _contextDp;

    public TimeCardViewRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<SchedNotFoundDP>> GetSchedNotFoundCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", punchReqDTO.ServiceID);
            param.Add("@BranchID", punchReqDTO.BranchID);
            param.Add("@PunchType", punchReqDTO.PunchType);
            param.Add("@PunchDate1", punchReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", punchReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_SCHEDULE_NOT_FOUND";
            return await conn.QueryAsync<SchedNotFoundDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<IEnumerable<SchedBeginSameEndTimeDP>> GetSchedBeginSameEndTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", periodReqDTO.ServiceID);
            param.Add("@BranchID", periodReqDTO.BranchID);
            param.Add("@PunchDate1", periodReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", periodReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_SCHED_BEGIN_SAME_END_TIME";
            return await conn.QueryAsync<SchedBeginSameEndTimeDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<IEnumerable<SchedEndSameBeginTimeDP>> GetSchedEndSameBeginTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", periodReqDTO.ServiceID);
            param.Add("@BranchID", periodReqDTO.BranchID);
            param.Add("@PunchDate1", periodReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", periodReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_SCHED_END_SAME_BEGIN_TIME";
            return await conn.QueryAsync<SchedEndSameBeginTimeDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }
}