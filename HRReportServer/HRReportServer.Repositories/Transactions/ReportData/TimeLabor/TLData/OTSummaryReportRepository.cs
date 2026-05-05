using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.OTSummaryReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;

public class OTSummaryReportRepository : IOTSummaryReportRepository
{
    private readonly HRReportDapper _contextDp;

    public OTSummaryReportRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<OTSummaryReportEmpDP>> GetOTSummaryReportEmpByParamAsync(OTSummaryReportEmpRequestDTO otSumEmpDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", otSumEmpDTO.ServiceID);
            param.Add("@BranchID", otSumEmpDTO.BranchID);
            param.Add("@PunchDate1", otSumEmpDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", otSumEmpDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", otSumEmpDTO.PersonID);
            param.Add("@HRStatus", otSumEmpDTO.HRStatus == "L" ? "" : otSumEmpDTO.HRStatus);
            param.Add("@Currency", otSumEmpDTO.Currency);
            param.Add("@EmpNo", otSumEmpDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_TL_DATA_OVERTIME_SUMMARY_BY_EMP";
            return await conn.QueryAsync<OTSummaryReportEmpDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<OTSummaryReportDeptDP>> GetOTSummaryReportDeptByParamAsync(OTSummaryReportRequestDTO otSumRepDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", otSumRepDTO.ServiceID);
            param.Add("@BranchID", otSumRepDTO.BranchID);
            param.Add("@PunchDate1", otSumRepDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", otSumRepDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", otSumRepDTO.PersonID);
            param.Add("@HRStatus", otSumRepDTO.HRStatus);
            param.Add("@Currency", otSumRepDTO.Currency);

            var sqlscript = "dbo.HR_SP_TL_DATA_OVERTIME_SUMMARY_BY_DEPT";
            return await conn.QueryAsync<OTSummaryReportDeptDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<OTSummaryReportOrgDP>> GetOTSummaryReportOrgByParamAsync(OTSummaryReportRequestDTO otSumRepDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", otSumRepDTO.ServiceID);
            param.Add("@BranchID", otSumRepDTO.BranchID);
            param.Add("@PunchDate1", otSumRepDTO.PunchDate1.ToString("yyyy-MM-dd"));
            param.Add("@PunchDate2", otSumRepDTO.PunchDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", otSumRepDTO.PersonID);
            param.Add("@HRStatus", otSumRepDTO.HRStatus);
            param.Add("@Currency", otSumRepDTO.Currency);

            var sqlscript = "dbo.HR_SP_TL_DATA_OVERTIME_SUMMARY_BY_ORG";
            return await conn.QueryAsync<OTSummaryReportOrgDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}