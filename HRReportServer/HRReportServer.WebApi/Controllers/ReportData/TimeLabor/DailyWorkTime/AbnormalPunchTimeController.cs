using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.DailyWorkTime;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AbnormalPunchTimeController
{
    private readonly IAbnormalPunchTimeService _abnormalPunchService;
    private readonly ILogger<AbnormalPunchTimeController> _logger;

    public AbnormalPunchTimeController(
        IAbnormalPunchTimeService abnormalPunchService,
        ILogger<AbnormalPunchTimeController> logger)
    {
        _abnormalPunchService = abnormalPunchService;
        _logger = logger;
    }

    [HttpPost("getabnormalfiveteen-collect-byperiod")]
    public async Task<ResponseNotification> GetAbnormalFiveteenMinuteCollectByParam([FromBody] DailyPunchTypeRequestDTO punchReqDTO)
    {
        try
        {
            var abnormalFiveteenMinute = await _abnormalPunchService.GetAbnormalFiveteenMinuteCollectByParamAsync(punchReqDTO);

            if (!abnormalFiveteenMinute.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", abnormalFiveteenMinute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during abnormal fiveteen minute");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}