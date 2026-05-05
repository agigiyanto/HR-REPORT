using AutoMapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class AbsentNoReasonService : IAbsentNoReasonService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public AbsentNoReasonService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<AbsentNoReasonDTO>> GetAbsentNoReasonCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        var absntReason = await _unitOfWorkDp.AbsentNoReasonRepository
            .GetAbsentNoReasonCollectByParamAsync(periodReqDTO);

        var data = _mapper.Map<IEnumerable<AbsentNoReasonDTO>>(absntReason);
        return data;
    }
}