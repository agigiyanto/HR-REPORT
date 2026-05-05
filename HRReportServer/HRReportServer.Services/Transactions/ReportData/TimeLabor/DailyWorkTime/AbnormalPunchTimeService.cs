using AutoMapper;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class AbnormalPunchTimeService : IAbnormalPunchTimeService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public AbnormalPunchTimeService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<AbnormalFiveteenMinuteDTO>> GetAbnormalFiveteenMinuteCollectByParamAsync(DailyPunchTypeRequestDTO punchReqDTO)
    {
        var abnormalFiveteenMinute = await _unitOfWorkDp.AbnormalPunchTimeRepository
            .GetAbnormalFiveteenMinuteCollectByParamAsync(punchReqDTO);

        var data = _mapper.Map<IEnumerable<AbnormalFiveteenMinuteDTO>>(abnormalFiveteenMinute);
        return data;
    }
}