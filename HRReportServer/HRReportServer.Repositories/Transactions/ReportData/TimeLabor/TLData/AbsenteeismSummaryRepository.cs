using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismSummary;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;

public class AbsenteeismSummaryRepository : IAbsenteeismSummaryRepository
{
    private readonly HRReportDapper _contextDp;

    public AbsenteeismSummaryRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<AbsenteeismSummaryAcmDP>> GetAbsenteeismSummaryAcmByParamAsync(AbsenteeismSumRequestDTO absentSumDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentSumDTO.ServiceID);
            param.Add("@BranchID", absentSumDTO.BranchID);
            param.Add("@PunchDate1", absentSumDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentSumDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentSumDTO.PersonID);
            param.Add("@HRStatus", absentSumDTO.HRStatus);
            param.Add("@Absent", absentSumDTO.Absent);
            param.Add("@AbsCnt1", absentSumDTO.AbsCnt1);
            param.Add("@AbsCnt2", absentSumDTO.AbsCnt2);
            param.Add("@IsUp", absentSumDTO.IsUp);

            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_SUMMARY_ACM";
            return await conn.QueryAsync<AbsenteeismSummaryAcmDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<AbsenteeismSummaryAcmDtDP>> GetAbsenteeismSummaryAcmDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentSumDtDTO.ServiceID);
            param.Add("@BranchID", absentSumDtDTO.BranchID);
            param.Add("@PunchDate1", absentSumDtDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentSumDtDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentSumDtDTO.PersonID);
            param.Add("@HRStatus", absentSumDtDTO.HRStatus);
            param.Add("@Absent", absentSumDtDTO.Absent);
            param.Add("@EmpNo", absentSumDtDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_SUMMARY_ACM_01";
            return await conn.QueryAsync<AbsenteeismSummaryAcmDtDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<AbsenteeismSummaryConDP>> GetAbsenteeismSummaryConByParamAsync(AbsenteeismSumRequestDTO absentSumDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentSumDTO.ServiceID);
            param.Add("@BranchID", absentSumDTO.BranchID);
            param.Add("@PunchDate1", absentSumDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentSumDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentSumDTO.PersonID);
            param.Add("@HRStatus", absentSumDTO.HRStatus);
            param.Add("@Absent", absentSumDTO.Absent);
            param.Add("@AbsCnt1", absentSumDTO.AbsCnt1);
            param.Add("@AbsCnt2", absentSumDTO.AbsCnt2);
            param.Add("@IsUp", absentSumDTO.IsUp);

            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_SUMMARY_CON";
            return await conn.QueryAsync<AbsenteeismSummaryConDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<AbsenteeismSummaryConDtDP>> GetAbsenteeismSummaryConDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentSumDtDTO.ServiceID);
            param.Add("@BranchID", absentSumDtDTO.BranchID);
            param.Add("@PunchDate1", absentSumDtDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentSumDtDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentSumDtDTO.PersonID);
            param.Add("@HRStatus", absentSumDtDTO.HRStatus);
            param.Add("@Absent", absentSumDtDTO.Absent);
            param.Add("@EmpNo", absentSumDtDTO.EmpNo);
            
            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_SUMMARY_CON_01";
            return await conn.QueryAsync<AbsenteeismSummaryConDtDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}