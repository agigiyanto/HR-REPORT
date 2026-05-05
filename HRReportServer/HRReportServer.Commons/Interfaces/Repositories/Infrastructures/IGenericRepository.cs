using System.Linq.Expressions;

namespace HRReportServer.Commons.Interfaces.Repositories.Infrastructures;

public interface IGenericRepository<T> where T : class
{
    Task<T> GetSingleByParamAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> GetCollectAll();
    IQueryable<T> GetCollectByParam(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task<bool> ExistsAsync(int id);
    void Update(T entity);
    void Delete(T entity);
    void DeleteRange(IEnumerable<T> entities);
}