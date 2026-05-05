using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;
using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;

public class RetirementSummaryRepository : IRetirementSummaryRepository
{
    private readonly HRReportDapper _contextDp;

    public RetirementSummaryRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<RetirementSummaryClassDP>> GetRetirementSummaryClassByParamAsync(RetirementSumRequestDTO retireSumDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", retireSumDTO.ServiceID);
            param.Add("@BranchID", retireSumDTO.BranchID);
            param.Add("@RetireDate1", retireSumDTO.RetireDate1.ToString("yyyy-MM-dd"));
            param.Add("@RetireDate2", retireSumDTO.RetireDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", retireSumDTO.PersonID);

            var sqlscirpt = "dbo.HR_SP_WA_RSGN_RETIREMENT_SUMMARY_CLASS";
            return await conn.QueryAsync<RetirementSummaryClassDP>(
                sqlscirpt,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<RetirementSummaryClassEmpDP>> GetRetirementSummaryClassEmpByParamAsync(RetirementSumClassEmpRequestDTO retireSumDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", retireSumDTO.ServiceID);
            param.Add("@BranchID", retireSumDTO.BranchID);
            param.Add("@RetireDate1", retireSumDTO.RetireDate1.ToString("yyyy-MM-dd"));
            param.Add("@RetireDate2", retireSumDTO.RetireDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", retireSumDTO.PersonID);
            param.Add("@Rsn_Code", retireSumDTO.Rsn_Code);

            var sqlscirpt = "dbo.HR_SP_WA_RSGN_RETIREMENT_SUMMARY_CLASS_01";
            return await conn.QueryAsync<RetirementSummaryClassEmpDP>(
                sqlscirpt,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<RetirementSummaryOrgDP>> GetRetirementSummaryOrgByParamAsync(RetirementSumOrgRequestDTO retireSumOrgDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", retireSumOrgDTO.ServiceID);
            param.Add("@BranchID", retireSumOrgDTO.BranchID);
            param.Add("@RetireDate1", retireSumOrgDTO.RetireDate1.ToString("yyyy-MM-dd"));
            param.Add("@RetireDate2", retireSumOrgDTO.RetireDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", retireSumOrgDTO.PersonID);
            param.Add("@RetireCode", retireSumOrgDTO.RetireCode);

            var sqlscirpt = "dbo.HR_SP_WA_RSGN_RETIREMENT_SUMMARY_ORG";
            return await conn.QueryAsync<RetirementSummaryOrgDP>(
                sqlscirpt,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<RetirementSummaryOrgEmpDP>> GetRetirementSummaryOrgEmpByParamAsync(RetirementSumOrgEmpRequestDTO retireSumOrgDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", retireSumOrgDTO.ServiceID);
            param.Add("@BranchID", retireSumOrgDTO.BranchID);
            param.Add("@RetireDate1", retireSumOrgDTO.RetireDate1.ToString("yyyy-MM-dd"));
            param.Add("@RetireDate2", retireSumOrgDTO.RetireDate2.ToString("yyyy-MM-dd"));
            param.Add("@PersonID", retireSumOrgDTO.PersonID);
            param.Add("@RetireCode", retireSumOrgDTO.RetireCode);
            param.Add("@OrgCode", retireSumOrgDTO.OrgCode);

            var sqlscirpt = "dbo.HR_SP_WA_RSGN_RETIREMENT_SUMMARY_ORG_01";
            return await conn.QueryAsync<RetirementSummaryOrgEmpDP>(
                sqlscirpt,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}