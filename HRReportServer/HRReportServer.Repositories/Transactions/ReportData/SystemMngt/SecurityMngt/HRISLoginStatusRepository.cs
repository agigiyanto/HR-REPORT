using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;
using HRReportServer.Business.Models.Entity.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Repositories.Contexts.Dapper;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace HRReportServer.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;

public class HRISLoginStatusRepository : IHRISLoginStatusRepository
{
    private readonly HRReportDapper _contextDp;

    public HRISLoginStatusRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<HRISLoginHistoryDP>> GetHRISLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", logHisReqDTO.ServiceID);
            param.Add("@BranchID", logHisReqDTO.BranchID);
            param.Add("@ActionDate1", logHisReqDTO.ActionDate1.ToString("yyyy-MM-dd"));
            param.Add("@ActionDate2", logHisReqDTO.ActionDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", logHisReqDTO.PersonID);
            param.Add("@HRStatus", logHisReqDTO.HRStatus);

            var sqlscript = "dbo.HR_SP_ZZ_SCRT_HRIS_LOGIN_HISTORY";
            return await conn.QueryAsync<HRISLoginHistoryDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<HRISNonLoginHistoryDP>> GetHRISNonLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", logHisReqDTO.ServiceID);
            param.Add("@BranchID", logHisReqDTO.BranchID);
            param.Add("@ActionDate1", logHisReqDTO.ActionDate1.ToString("yyyy-MM-dd"));
            param.Add("@ActionDate2", logHisReqDTO.ActionDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", logHisReqDTO.PersonID);
            param.Add("@HRStatus", logHisReqDTO.HRStatus);

            var sqlscript = "dbo.HR_SP_ZZ_SCRT_HRIS_NON_LOGIN_HISTORY";
            return await conn.QueryAsync<HRISNonLoginHistoryDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<HRISNeverLoggedInDP>> GetHRISNeverLoggedInByParamAsync(HRISNeverLoggedInRequestDTO neverLogReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", neverLogReqDTO.ServiceID);
            param.Add("@BranchID", neverLogReqDTO.BranchID);
            param.Add("@PersonID", neverLogReqDTO.PersonID);
            param.Add("@HRStatus", neverLogReqDTO.HRStatus);

            var sqlscript = "dbo.HR_SP_ZZ_SCRT_HRIS_NEVER_LOGGED_IN";
            return await conn.QueryAsync<HRISNeverLoggedInDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}