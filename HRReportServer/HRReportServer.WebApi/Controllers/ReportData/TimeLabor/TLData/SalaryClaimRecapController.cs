using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SalaryClaimRecapController : ControllerBase
{
    private readonly ISalaryClaimRecapService _salClaimService;
    private readonly ILogger<SalaryClaimRecapController> _logger;

    public SalaryClaimRecapController(
        ISalaryClaimRecapService salClaimService,
        ILogger<SalaryClaimRecapController> logger)
    {
        _salClaimService = salClaimService;
        _logger = logger;
    }

    [HttpPost("getsalaryclaimrecap-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryClaimRecapByParam([FromBody] SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        try
        {
            var salClaimRecap = await _salClaimService.GetSalaryClaimRecapByParamAsync(salClaReqDTO);

            if (!salClaimRecap.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salClaimRecap);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary claim recapitulation");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getsalaryclaimrecap01-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryClaimRecapTotByParam([FromBody] SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        try
        {
            var salClaimRecap = await _salClaimService.GetSalaryClaimRecapTotByParamAsync(salClaReqDTO);

            if (!salClaimRecap.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salClaimRecap);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary claim recapitulation total");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("salaryclaimrecap-export-excel")]
    public async Task<IActionResult> SalaryClaimRecapExportExcel()
    {
        SalaryClaimRecapFileRequestDTO? salClaimReqDTO = new SalaryClaimRecapFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                salClaimReqDTO = JsonSerializer.Deserialize<SalaryClaimRecapFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _salClaimService.SalaryClaimRecapExportExcelAsync(workbook, salClaimReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var fileName = "SalaryClaimRecap.xlsx";

            return File(stream.ToArray(), contentType, fileName);

            /*using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();*/

            //return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryClaimRecap.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary claim recapitulation export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}