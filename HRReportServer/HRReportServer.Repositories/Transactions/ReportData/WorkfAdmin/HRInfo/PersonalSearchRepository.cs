using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;
using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;

public class PersonalSearchRepository : IPersonalSearchRepository
{
    private readonly HRReportDapper _contextDp;

    public PersonalSearchRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<PersonalDataDP>> GetPersonalDataByParamAsync(PersonalDataRequestDTO personalReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", "PT");
            param.Add("@BranchID", 1);
            param.Add("@PersonID", "PWADMIN");
            param.Add("@HRStatus", personalReqDTO.HRStatus);
            param.Add("@EmpNo", personalReqDTO.EmpNo);
            param.Add("@IsParticip", personalReqDTO.IsParticip);

            var sqlscript = "dbo.HR_SP_WA_INFO_PERSONAL_DATA";
            return await conn.QueryAsync<PersonalDataDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<PersonalDataPhtDP>> GetPersonalDataPhtByParamAsync(PersonalDataPhtRequestDTO personalReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", "PT");
            param.Add("@HRStatus", personalReqDTO.HRStatus);
            param.Add("@EmpNo", personalReqDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_WA_INFO_PERSONAL_DATA_PHT";
            return await conn.QueryAsync<PersonalDataPhtDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<PersonalSearchDP>> GetPersonalSearchByParamAsync(PersonalSearchRequestDTO personalReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", personalReqDTO.ServiceID);
            param.Add("@BranchID", personalReqDTO.BranchID);
            param.Add("@PersonID", personalReqDTO.PersonID);
            param.Add("@HRStatus", personalReqDTO.HRStatus);
            param.Add("@HireDate1", personalReqDTO.HireDate1);
            param.Add("@HireDate2", personalReqDTO.HireDate2);
            param.Add("@RetireDate1", personalReqDTO.RetireDate1);
            param.Add("@RetireDate2", personalReqDTO.RetireDate2);
            param.Add("@EmpNo", personalReqDTO.EmpNo);
            //param.Add("@UnionMore", personalReqDTO.UnionMore ? 1 : 0);
            param.Add("@ProdWorker", personalReqDTO.ProdWorker ? 1 : 0);

            var sqlscript = "dbo.HR_SP_WA_INFO_PERSONAL_SEARCH";
            return await conn.QueryAsync<PersonalSearchDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}