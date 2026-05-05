using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Business.Models.Entity.Administration;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Contexts.Dapper;
using HRReportServer.Repositories.Infrastructures;
using HRReportServer.Business.Models.DTO;
using System.Xml.Linq;
using Dapper;
using System.Data;

namespace HRReportServer.Repositories.Transactions.Administration;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    private readonly HRReportDapper _contextDp;

    public UserRepository(HRReportContext context, HRReportDapper contextDp) : base(context, contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<ValidationDTO> SaveUserAccessLogAsync(XElement xmlData)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@XmlData", xmlData.ToString());

            var sqlscript = "dbo.HR_SP_BS_USER_ACCESS_LOG_SAVE";
            return await conn.QuerySingleAsync<ValidationDTO>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}