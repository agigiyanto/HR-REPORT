using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.DailyWorkTimeView;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;

public class DailyWorkTimeViewRepository : IDailyWorkTimeViewRepository
{
    private readonly HRReportDapper _contextDp;

    public DailyWorkTimeViewRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<DailyWorkTimeViewDP>> GetDailyWorkTimeViewByParamAsync(DailyWorkTimeViewRequestDTO workTimeReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", workTimeReqDTO.ServiceID);
            param.Add("@BranchID", workTimeReqDTO.BranchID);
            param.Add("@PunchDate1", workTimeReqDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", workTimeReqDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", workTimeReqDTO.PersonID);
            param.Add("@HRStatus", workTimeReqDTO.HRStatus);
            param.Add("@EmpNo", workTimeReqDTO.EmpNo);
            param.Add("@IsSC", workTimeReqDTO.IsSC);

            var sqlscript = "dbo.HR_SP_TL_DATA_DAILY_WORK_TIME_VIEW";
            return await conn.QueryAsync<DailyWorkTimeViewDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}