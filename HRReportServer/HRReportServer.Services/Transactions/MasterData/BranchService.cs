using AutoMapper;
using HRReportServer.Business.Models.DTO.MasterData;
using HRReportServer.Commons.Interfaces.Repositories.Unity;
using HRReportServer.Commons.Interfaces.Services.MasterData;

namespace HRReportServer.Services.Transactions.MasterData;

public class BranchService : IBranchService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public BranchService(
        IMapper mapper,
        IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<BranchDTO>> GetBranchCollectAllAsync()
    {
        var branch = _unitOfWork.BranchRepository
            .GetCollectAll();

        var data = _mapper.Map<IEnumerable<BranchDTO>>(branch);
        return data;
    }

    public async Task<IEnumerable<BranchDTO>> GetBranchCollectAllActiveAsync()
    {
        var branch = _unitOfWork.BranchRepository
            .GetCollectByParam(a => a.Eff_Status == 'A');

        var data = _mapper.Map<IEnumerable<BranchDTO>>(branch);
        return data;
    }
}