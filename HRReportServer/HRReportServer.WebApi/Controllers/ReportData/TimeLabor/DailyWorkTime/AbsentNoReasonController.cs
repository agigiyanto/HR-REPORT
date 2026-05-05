using System.ComponentModel.DataAnnotations;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.DailyWorkTime;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AbsentNoReasonController : ControllerBase
{
    private readonly IAbsentNoReasonService _absentService;
    private readonly ILogger<AbsentNoReasonController> _logger;

    public AbsentNoReasonController(
        IAbsentNoReasonService absentService,
        ILogger<AbsentNoReasonController> logger)
    {
        _absentService = absentService;
        _logger = logger;
    }

    [HttpPost("getabsentnoreason-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsentNoReasonCollectByParam([FromBody] BasicPeriodRequestDTO periodReqDTO)
    {
        try
        {
            var absntReason = await _absentService.GetAbsentNoReasonCollectByParamAsync(periodReqDTO);

            if (!absntReason.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absntReason);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absent no reason");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}