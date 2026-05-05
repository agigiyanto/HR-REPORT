using HRReportServer.Business.Models.DTO.BasicSetting;
using HRReportServer.Business.Models.DTO.BasicSetting.Request;

namespace HRReportServer.Commons.Interfaces.Services.BasicSetting;

public interface ICommonCodeService
{
    Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectAllAsync();
    Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectAllActiveAsync();
    Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectByParamAsync(CommonCodeRequestDTO commRepDTO);
}