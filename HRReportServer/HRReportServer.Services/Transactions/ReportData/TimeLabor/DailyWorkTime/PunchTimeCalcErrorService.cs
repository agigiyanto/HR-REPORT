using AutoMapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class PunchTimeCalcErrorService : IPunchTimeCalcErrorService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public PunchTimeCalcErrorService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<PunchTypeErrorDTO>> GetPunchTypeErrorCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        var punchError = await _unitOfWorkDp.PunchTimeCalcErrorRepository
            .GetPunchTypeErrorCollectByParamAsync(punchReqDTO);

        var data = _mapper.Map<IEnumerable<PunchTypeErrorDTO>>(punchError);
        return data;
    }

    public async Task<IEnumerable<PunchTypeSkipDTO>> GetPunchTypeSkipCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        var punchSkip = await _unitOfWorkDp.PunchTimeCalcErrorRepository
            .GetPunchTypeSkipCollectByParamAsync(punchReqDTO);

        var data = _mapper.Map<IEnumerable<PunchTypeSkipDTO>>(punchSkip);
        return data;
    }

    public async Task<IEnumerable<PunchTimeNotCompDTO>> GetPunchTimeNotCompCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        var punchTime = await _unitOfWorkDp.PunchTimeCalcErrorRepository
            .GetPunchTimeNotCompCollectByParamAsync(periodReqDTO);

        var data = _mapper.Map<IEnumerable<PunchTimeNotCompDTO>>(punchTime);
        return data;
    }
}