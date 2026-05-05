using System.Xml.Linq;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.Entity.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Infrastructures;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;

public interface IUserRepository : IGenericRepository<User>
{
    Task<ValidationDTO> SaveUserAccessLogAsync(XElement xmlData);
}