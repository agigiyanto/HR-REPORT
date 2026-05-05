using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.DailyWorkTime;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SalaryClaimDataController : ControllerBase
{
    private readonly ISalaryClaimDataService _salClaimService;
    private readonly ILogger<SalaryClaimDataController> _logger;

    public SalaryClaimDataController(
        ISalaryClaimDataService salClaimService,
        ILogger<SalaryClaimDataController> logger)
    {
        _salClaimService = salClaimService;
        _logger = logger;
    }

    [HttpPost("getsalaryclaimdata-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryClaimDataByParam([FromBody] SalaryClaimDataRequestDTO salClaReqDTO)
    {
        try
        {
            var salClaimData = await _salClaimService.GetSalaryClaimDataByParamAsync(salClaReqDTO);

            if (!salClaimData.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salClaimData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary claim data");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("setsalaryclaimdata-entry")]
    public async Task<ResponseNotification> SetSalaryClaimDataEntry([FromBody] SalaryClaimDataEntryDTO salClaimDTO)
    {
        try
        {
            var salClaimEntry = await _salClaimService.SaveSalaryClaimDataAsync(salClaimDTO);

            if (salClaimEntry.Code != 201)
                return new ResponseNotification(false, StatusCodes.Status500InternalServerError, "Server Error", null);

            return new ResponseNotification(true, StatusCodes.Status201Created, "Success", salClaimEntry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during save salary claim data");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("salaryclaimdata-export-excel")]
    public async Task<IActionResult> SalaryClaimDataExportExcel()
    {
        SalaryClaimDataFileRequestDTO? salClaimReqDTO = new SalaryClaimDataFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                salClaimReqDTO = JsonSerializer.Deserialize<SalaryClaimDataFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _salClaimService.SalaryClaimDataExportExcelAsync(workbook, salClaimReqDTO!);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var fileName = "SalaryClaimData.xlsx";

            return File(stream.ToArray(), contentType, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary claim data export export");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}