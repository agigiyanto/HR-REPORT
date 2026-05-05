using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.MasterData;
using HRReportServer.Commons.Interfaces.Repositories.Unity;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Transactions.Administration;
using HRReportServer.Repositories.Transactions.BasicSetting;
using HRReportServer.Repositories.Transactions.MasterData;
using Microsoft.EntityFrameworkCore.Storage;

namespace HRReportServer.Repositories.Unity;

public class UnitOfWork : IUnitOfWork
{
    private readonly HRReportContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(HRReportContext context)
    {
        _context = context;
    }

    private IUserRepository? userRepository;
    private ICommonCodeRepository? commonCodeRepository;
    private IBranchRepository? branchRepository;

    public IUserRepository UserRepository => userRepository ??= new UserRepository(_context, null);
    public ICommonCodeRepository CommonCodeRepository => commonCodeRepository ??= new CommonCodeRepository(_context, null);
    public IBranchRepository BranchRepository => branchRepository ??= new BranchRepository(_context, null);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    private bool disposed = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing) _context.Dispose();
        }
        disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}