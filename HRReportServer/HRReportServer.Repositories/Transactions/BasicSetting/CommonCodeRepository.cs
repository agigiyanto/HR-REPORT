using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.BasicSetting.Request;
using HRReportServer.Business.Models.Entity.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Contexts.Dapper;
using HRReportServer.Repositories.Infrastructures;

namespace HRReportServer.Repositories.Transactions.BasicSetting;

public class CommonCodeRepository : GenericRepository<CommonCode>, ICommonCodeRepository
{
    private readonly HRReportDapper _contextDp;

    public CommonCodeRepository(HRReportContext context, HRReportDapper contextDp) : base(context, contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<CommonCodeDP>> GetCommonCodeByParamAsync(CommonCodeRequestDTO commRepDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ClassCd", commRepDTO.ClassCd);

            var sqlscript = "dbo.HR_SP_BS_COMMON_CODE";
            return await conn.QueryAsync<CommonCodeDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}