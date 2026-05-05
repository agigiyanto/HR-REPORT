using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;

public class AbsenteeismReportRepository : IAbsenteeismReportRepository
{
    private readonly HRReportDapper _contextDp;

    public AbsenteeismReportRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<AbsenteeismReportDP>> GetAbsenteeismReportByParamAsync(AbsenteeismRepRequestDTO absentRepDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentRepDTO.ServiceID);
            param.Add("@BranchID", absentRepDTO.BranchID);
            param.Add("@PunchDate1", absentRepDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentRepDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentRepDTO.PersonID);
            param.Add("@HRStatus", absentRepDTO.HRStatus);

            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_REPORT";
            return await conn.QueryAsync<AbsenteeismReportDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<AbsenteeismReportEmpDP>> GetAbsenteeismReportEmpByParamAsync(AbsenteeismRepEmpRequestDTO absentRepEmpDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", absentRepEmpDTO.ServiceID);
            param.Add("@BranchID", absentRepEmpDTO.BranchID);
            param.Add("@PunchDate1", absentRepEmpDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", absentRepEmpDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", absentRepEmpDTO.PersonID);
            param.Add("@HRStatus", absentRepEmpDTO.HRStatus);
            param.Add("@WorkStatus", absentRepEmpDTO.WorkStatus);

            var sqlscript = "dbo.HR_SP_TL_DATA_ABSENTEEISM_REPORT_01";
            return await conn.QueryAsync<AbsenteeismReportEmpDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}