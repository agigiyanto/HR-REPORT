using AutoMapper;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class TimeCardViewService : ITimeCardViewService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public TimeCardViewService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SchedNotFoundDTO>> GetSchedNotFoundCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        var schedNotFound = await _unitOfWorkDp.TimeCardViewRepository
            .GetSchedNotFoundCollectByParamAsync(punchReqDTO);

        var data = _mapper.Map<IEnumerable<SchedNotFoundDTO>>(schedNotFound);
        return data;
    }

    public async Task<IEnumerable<SchedBeginSameEndTimeDTO>> GetSchedBeginSameEndTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        var schedBegin = await _unitOfWorkDp.TimeCardViewRepository
            .GetSchedBeginSameEndTimeCollectByParamAsync(periodReqDTO);

        var data = _mapper.Map<IEnumerable<SchedBeginSameEndTimeDTO>>(schedBegin);
        return data;
    }

    public async Task<IEnumerable<SchedEndSameBeginTimeDTO>> GetSchedEndSameBeginTimeCollectByParamAsync(BasicPeriodRequestDTO periodReqDTO)
    {
        var schedEnd = await _unitOfWorkDp.TimeCardViewRepository
            .GetSchedEndSameBeginTimeCollectByParamAsync(periodReqDTO);

        var data = _mapper.Map<IEnumerable<SchedEndSameBeginTimeDTO>>(schedEnd);
        return data;
    }
}