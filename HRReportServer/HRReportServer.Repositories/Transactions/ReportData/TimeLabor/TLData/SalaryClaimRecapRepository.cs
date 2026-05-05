using System.Data;
using ClosedXML.Excel;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;

public class SalaryClaimRecapRepository : ISalaryClaimRecapRepository
{
    private readonly HRReportDapper _contextDp;

    public SalaryClaimRecapRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<SalaryClaimRecapDP>> GetSalaryClaimRecapByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", salClaReqDTO.ServiceID);
            param.Add("@BranchID", salClaReqDTO.BranchID);
            param.Add("@Period", salClaReqDTO.Ppayym);
            param.Add("@PersonID", salClaReqDTO.PersonID);
            param.Add("@HRStatus", salClaReqDTO.HRStatus);
            param.Add("@EmpNo", salClaReqDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_TL_DATA_SALARY_CLAIM_RECAP";
            return await conn.QueryAsync<SalaryClaimRecapDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<SalaryClaimRecapTotDP>> GetSalaryClaimRecapTotByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", salClaReqDTO.ServiceID);
            param.Add("@BranchID", salClaReqDTO.BranchID);
            param.Add("@Period", salClaReqDTO.Ppayym);
            param.Add("@PersonID", salClaReqDTO.PersonID);
            param.Add("@HRStatus", salClaReqDTO.HRStatus);
            param.Add("@EmpNo", salClaReqDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_TL_DATA_SALARY_CLAIM_RECAP_01";
            return await conn.QueryAsync<SalaryClaimRecapTotDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}