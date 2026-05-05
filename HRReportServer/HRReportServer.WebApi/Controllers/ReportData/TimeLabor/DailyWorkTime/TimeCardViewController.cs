using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.DailyWorkTime;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TimeCardViewController : ControllerBase
{
    private readonly ITimeCardViewService _timeCardService;
    private readonly ILogger<TimeCardViewController> _logger;

    public TimeCardViewController(
        ITimeCardViewService timeCardService,
        ILogger<TimeCardViewController> logger)
    {
        _timeCardService = timeCardService;
        _logger = logger;
    }

    [HttpPost("getschednotfound-collect-byperiod")]
    public async Task<ResponseNotification> GetSchedNotFoundCollectByParam([FromBody] DailyPunchTypeRequestDTO punchReqDTO)
    {
        try
        {
            var schedNotFound = await _timeCardService.GetSchedNotFoundCollectByParamAsync(punchReqDTO);

            if (!schedNotFound.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", schedNotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during schedule not found");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getschedbeginsame-endtime-collect-byperiod")]
    public async Task<ResponseNotification> GetSchedBeginSameEndTimeCollectByParam([FromBody] BasicPeriodRequestDTO periodReqDTO)
    {
        try
        {
            var schedBegin = await _timeCardService.GetSchedBeginSameEndTimeCollectByParamAsync(periodReqDTO);

            if (!schedBegin.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", schedBegin);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during schedule begin same as end time");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getschedendsame-begintime-collect-byperiod")]
    public async Task<ResponseNotification> GetSchedEndSameBeginTimeCollectByParam([FromBody] BasicPeriodRequestDTO periodReqDTO)
    {
        try
        {
            var schedEnd = await _timeCardService.GetSchedEndSameBeginTimeCollectByParamAsync(periodReqDTO);

            if (!schedEnd.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", schedEnd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during schedule end same as begin time");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}