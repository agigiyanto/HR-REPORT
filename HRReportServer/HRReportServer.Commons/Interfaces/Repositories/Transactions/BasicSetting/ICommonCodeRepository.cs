using HRReportServer.Business.Models.DTO.BasicSetting.Request;
using HRReportServer.Business.Models.Entity.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Infrastructures;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;

public interface ICommonCodeRepository : IGenericRepository<CommonCode>
{
    Task<IEnumerable<CommonCodeDP>> GetCommonCodeByParamAsync(CommonCodeRequestDTO commRepDTO);
}