using System.Data;
using System.Xml.Linq;
using Dapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class SalaryClaimDataRepository : ISalaryClaimDataRepository
{
    private readonly HRReportDapper _contextDp;

    public SalaryClaimDataRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<SalaryClaimDataDP>> GetSalaryClaimDataByParamAsync(SalaryClaimDataRequestDTO salClaReqDTO)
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

            var sqlscript = "dbo.HR_SP_TL_DAILY_SALARY_CLAIM_DATA";
            return await conn.QueryAsync<SalaryClaimDataDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<ValidationDTO> SaveSalaryClaimDataAsync(XElement xmlData)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@XmlData", xmlData.ToString());

            var sqlscript = "dbo.HR_SP_TL_DAILY_SALARY_CLAIM_SAVE";
            return await conn.QuerySingleAsync<ValidationDTO>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}