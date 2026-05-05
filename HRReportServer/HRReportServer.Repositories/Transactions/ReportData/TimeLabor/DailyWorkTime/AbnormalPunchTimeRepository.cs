using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class AbnormalPunchTimeRepository : IAbnormalPunchTimeRepository
{
    private readonly HRReportDapper _contextDp;

    public AbnormalPunchTimeRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<AbnormalFiveteenMinuteDP>> GetAbnormalFiveteenMinuteCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", punchReqDTO.ServiceID);
            param.Add("@BranchID", punchReqDTO.BranchID);
            param.Add("@PunchType", punchReqDTO.PunchType);
            param.Add("@PunchDate1", punchReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", punchReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_ABNORMAL_FIVETEEN_MINUTE";
            return await conn.QueryAsync<AbnormalFiveteenMinuteDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }
}