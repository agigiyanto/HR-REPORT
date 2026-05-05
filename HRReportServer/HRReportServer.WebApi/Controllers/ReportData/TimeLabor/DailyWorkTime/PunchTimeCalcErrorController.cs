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
public class PunchTimeCalcErrorController : ControllerBase
{
    private readonly IPunchTimeCalcErrorService _punchTimeService;
    private readonly ILogger<PunchTimeCalcErrorController> _logger;

    public PunchTimeCalcErrorController(
        IPunchTimeCalcErrorService punchTimeService,
        ILogger<PunchTimeCalcErrorController> logger)
    {
        _punchTimeService = punchTimeService;
        _logger = logger;
    }

    [HttpPost("getpunchtype-error-collect-byperiod")]
    public async Task<ResponseNotification> GetPunchTypeErrorCollectByParam([FromBody] DailyPunchTypeRequestDTO punchReqDTO)
    {
        try
        {
            var punchError = await _punchTimeService.GetPunchTypeErrorCollectByParamAsync(punchReqDTO);

            if (!punchError.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", punchError);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during punch type error");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getpunchtype-skip-collect-byperiod")]
    public async Task<ResponseNotification> GetPunchTypeSkipCollectByParam([FromBody] DailyPunchTypeRequestDTO punchReqDTO)
    {
        try
        {
            var punchSkip = await _punchTimeService.GetPunchTypeSkipCollectByParamAsync(punchReqDTO);

            if (!punchSkip.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", punchSkip);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during punch type skip");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getpunchtime-notcomp-collect-byperiod")]
    public async Task<ResponseNotification> GetPunchTimeNotCompCollectByParam([FromBody] BasicPeriodRequestDTO periodReqDTO)
    {
        try
        {
            var punchTime = await _punchTimeService.GetPunchTimeNotCompCollectByParamAsync(periodReqDTO);

            if (!punchTime.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", punchTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during punch time not completed");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}