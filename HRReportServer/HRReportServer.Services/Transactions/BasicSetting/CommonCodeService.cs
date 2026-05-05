using AutoMapper;
using HRReportServer.Business.Models.DTO.BasicSetting;
using HRReportServer.Business.Models.DTO.BasicSetting.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.BasicSetting;

namespace HRReportServer.Services.Transactions.BasicSetting;

public class CommonCodeService : ICommonCodeService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public CommonCodeService(
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectAllAsync()
    {
        var commonCode = _unitOfWork.CommonCodeRepository
            .GetCollectAll();

        var data = _mapper.Map<IEnumerable<CommonCodeDTO>>(commonCode);
        return data;
    }

    public async Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectAllActiveAsync()
    {
        var commonCode = _unitOfWork.CommonCodeRepository
            .GetCollectByParam(a => a.Eff_Status == 'A');

        var data = _mapper.Map<IEnumerable<CommonCodeDTO>>(commonCode);
        return data;
    }

    public async Task<IEnumerable<CommonCodeDTO>> GetCommonCodeCollectByParamAsync(CommonCodeRequestDTO commRepDTO)
    {
        var commonCode = await _unitOfWorkDp.CommonCodeRepository
            .GetCommonCodeByParamAsync(commRepDTO);

        var data = _mapper.Map<IEnumerable<CommonCodeDTO>>(commonCode);
        return data;
    }
}