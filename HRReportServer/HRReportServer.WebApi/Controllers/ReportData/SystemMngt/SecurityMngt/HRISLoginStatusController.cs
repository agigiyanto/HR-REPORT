using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.SystemMngt.SecurityMngt;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class HRISLoginStatusController : ControllerBase
{
    private readonly IHRISLoginStatusService _logStatusService;
    private readonly ILogger<HRISLoginStatusController> _logger;

    public HRISLoginStatusController(
        IHRISLoginStatusService logStatusService,
        ILogger<HRISLoginStatusController> logger)
    {
        _logStatusService = logStatusService;
        _logger = logger;
    }

    [HttpPost("gethrisloginhistory-collect-byperiod")]
    public async Task<ResponseNotification> GetHRISLoginHistoryByParam([FromBody] HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        try
        {
            var logHistory = await _logStatusService.GetHRISLoginHistoryByParamAsync(logHisReqDTO);

            if (!logHistory.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", logHistory);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris login history");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("gethrisnonloginhistory-collect-byperiod")]
    public async Task<ResponseNotification> GetHRISNonLoginHistoryByParam([FromBody] HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        try
        {
            var everLogged = await _logStatusService.GetHRISNonLoginHistoryByParamAsync(logHisReqDTO);

            if (!everLogged.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", everLogged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris non-login history");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("gethrisneverloggedin-collect-byparam")]
    public async Task<ResponseNotification> GetHRISNeverLoggedInByParam([FromBody] HRISNeverLoggedInRequestDTO neverLogReqDTO)
    {
        try
        {
            var neverLogged = await _logStatusService.GetHRISNeverLoggedInByParamAsync(neverLogReqDTO);

            if (!neverLogged.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", neverLogged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris never logged in");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("hrisloginhistory-export-excel")]
    public async Task<IActionResult> HRISLoginHistoryExportExcel([FromBody] HRISLoginHistoryFileRequestDTO logHisReqDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _logStatusService.HRISLoginHistoryExportExcelAsync(workbook, logHisReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "HRISLoginHistory.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris login history export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("hrisnonloginhistory-export-excel")]
    public async Task<IActionResult> HRISNonLoginHistoryExportExcel([FromBody] HRISNonLoginHistoryFileRequestDTO nonLogReqDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _logStatusService.HRISNonLoginHistoryExportExcelAsync(workbook, nonLogReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "HRISNonLoginHistory.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris non-login history export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("hrisneverloggedin-export-excel")]
    public async Task<IActionResult> HRISNeverLoggedInExportExcel([FromBody] HRISNeverLoggedInFileRequestDTO neverLogReqDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _logStatusService.HRISNeverLoggedInExportExcelAsync(workbook, neverLogReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "HRISNeverLoggedIn.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during hris never logged in export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}