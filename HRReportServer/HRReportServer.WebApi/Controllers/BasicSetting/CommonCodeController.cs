using HRReportServer.Business.Models.DTO.BasicSetting.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.BasicSetting;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.BasicSetting;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CommonCodeController : ControllerBase
{
    private readonly ICommonCodeService _commonCodeService;
    private readonly ILogger<CommonCodeController> _logger;

    public CommonCodeController(
        ICommonCodeService commonCodeService,
        ILogger<CommonCodeController> logger)
    {
        _commonCodeService = commonCodeService;
        _logger = logger;
    }

    [HttpGet("getcommoncode-collect-all")]
    public async Task<ResponseNotification> GetCommonCodeCollectAll()
    {
        try
        {
            var commonCode = await _commonCodeService.GetCommonCodeCollectAllAsync();

            if (!commonCode.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", commonCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during common code master");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpGet("getcommoncode-collect-all-active")]
    public async Task<ResponseNotification> GetCommonCodeCollectAllActive()
    {
        try
        {
            var commonCode = await _commonCodeService.GetCommonCodeCollectAllActiveAsync();

            if (!commonCode.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", commonCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during common code master");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getcommoncode-collect-byparam")]
    public async Task<ResponseNotification> GetCommonCodeCollectByParam([FromBody] CommonCodeRequestDTO commRepDT)
    {
        try
        {
            var commonCode = await _commonCodeService.GetCommonCodeCollectByParamAsync(commRepDT);

            if (!commonCode.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", commonCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during common code master");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }
}