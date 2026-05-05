using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DailyWorkTimeViewController : ControllerBase
{
    private readonly IDailyWorkTimeViewService _workTimeService;
    private readonly ILogger<DailyWorkTimeViewController> _logger;

    public DailyWorkTimeViewController(
        IDailyWorkTimeViewService workTimeService,
        ILogger<DailyWorkTimeViewController> logger)
    {
        _workTimeService = workTimeService;
        _logger = logger;
    }

    //[ResponseCache(Duration = 300)]
    //[RequestTimeout(300000)] // 5 minutes in milliseconds
    [HttpPost("getdailyworktime-collect-byperiod")]
    public async Task<ResponseNotification> GetDailyWorkTimeViewByParam([FromBody] DailyWorkTimeViewRequestDTO workTimeReqDTO)
    {
        try
        {
            var dailyWorkTime = await _workTimeService.GetDailyWorkTimeViewByParamAsync(workTimeReqDTO);

            if (!dailyWorkTime.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", dailyWorkTime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during daily work time view");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("dailyworktime-export-excel")]
    public async Task<IActionResult> DailyWorkTimeViewExportExcel() //[FromBody] DailyWorkTimeFileRequestDTO workTimeReqDTO
    {
        DailyWorkTimeFileRequestDTO? workTimeReqDTO = new DailyWorkTimeFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                workTimeReqDTO = JsonSerializer.Deserialize<DailyWorkTimeFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _workTimeService.DailyWorkTimeViewExportExcelAsync(workbook, workTimeReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "DailyWorkTimeView.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during daily work time view export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}