using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class PunchTimeCalcErrorRepository : IPunchTimeCalcErrorRepository
{
    private readonly HRReportDapper _contextDp;

    public PunchTimeCalcErrorRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<PunchTypeErrorDP>> GetPunchTypeErrorCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", punchReqDTO.ServiceID);
            param.Add("@BranchID", punchReqDTO.BranchID);
            param.Add("@PunchType", punchReqDTO.PunchType);
            param.Add("@PunchDate1", punchReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", punchReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_PUNCH_TYPE_ERROR";
            return await conn.QueryAsync<PunchTypeErrorDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<IEnumerable<PunchTypeSkipDP>> GetPunchTypeSkipCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", punchReqDTO.ServiceID);
            param.Add("@BranchID", punchReqDTO.BranchID);
            param.Add("@PunchType", punchReqDTO.PunchType);
            param.Add("@PunchDate1", punchReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", punchReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_PUNCH_TYPE_SKIP";
            return await conn.QueryAsync<PunchTypeSkipDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<IEnumerable<PunchTimeNotCompDP>> GetPunchTimeNotCompCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", periodReqDTO.ServiceID);
            param.Add("@BranchID", periodReqDTO.BranchID);
            param.Add("@PunchDate1", periodReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", periodReqDTO.PunchDate2.ToString("yyyy-MM-dd"));

            var sqlscript = "dbo.HR_SP_TL_DAILY_PUNCH_TIME_NOT_COMPLETED";
            return await conn.QueryAsync<PunchTimeNotCompDP>(sqlscript, param, commandType: CommandType.StoredProcedure);
        }
    }
}