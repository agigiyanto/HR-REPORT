using System.Linq.Expressions;
using HRReportServer.Commons.Interfaces.Repositories.Infrastructures;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Contexts.Dapper;
using Microsoft.EntityFrameworkCore;

namespace HRReportServer.Repositories.Infrastructures;

public abstract class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly HRReportContext _context;
    protected readonly HRReportDapper _contextDp;
    protected readonly DbSet<T> _dbSet;

    protected GenericRepository(
        HRReportContext context,
        HRReportDapper contextDp)
    {
        _context = context;
        _contextDp = contextDp;
        _dbSet = context.Set<T>();
    }

    public async Task<T> GetSingleByParamAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).FirstOrDefaultAsync();
    }

    public IQueryable<T> GetCollectAll()
    {
        return _dbSet.AsQueryable();
    }

    public IQueryable<T> GetCollectByParam(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public virtual async Task<bool> ExistsAsync(int id)
    {
        return await _dbSet.FindAsync(id) != null;
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual void DeleteRange(IEnumerable<T> entities)
    {
        _dbSet.RemoveRange(entities);
    }
}