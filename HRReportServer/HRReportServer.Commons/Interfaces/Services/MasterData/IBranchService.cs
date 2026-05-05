using HRReportServer.Business.Models.DTO.MasterData;

namespace HRReportServer.Commons.Interfaces.Services.MasterData;

public interface IBranchService
{
    Task<IEnumerable<BranchDTO>> GetBranchCollectAllAsync();
    Task<IEnumerable<BranchDTO>> GetBranchCollectAllActiveAsync();
}