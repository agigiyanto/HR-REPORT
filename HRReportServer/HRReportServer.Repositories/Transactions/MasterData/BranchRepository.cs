using HRReportServer.Business.Models.Entity.MasterData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.MasterData;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Contexts.Dapper;
using HRReportServer.Repositories.Infrastructures;

namespace HRReportServer.Repositories.Transactions.MasterData;

public class BranchRepository : GenericRepository<Branch>, IBranchRepository
{
    public BranchRepository(HRReportContext context, HRReportDapper contextDp) : base(context, contextDp)
    {
    }
}