using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.MasterData;

namespace HRReportServer.Commons.Interfaces.Repositories.Unity;

public interface IUnitOfWork : IDisposable
{
    IUserRepository UserRepository { get; }
    ICommonCodeRepository CommonCodeRepository { get; }
    IBranchRepository BranchRepository { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}