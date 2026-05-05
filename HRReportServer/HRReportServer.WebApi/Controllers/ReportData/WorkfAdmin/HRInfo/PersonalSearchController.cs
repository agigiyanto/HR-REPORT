using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.WorkfAdmin.HRInfo;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PersonalSearchController : ControllerBase
{
    private readonly IPersonalSearchService _persSearchService;
    private readonly ILogger<PersonalSearchController> _logger;

    public PersonalSearchController(
        IPersonalSearchService persSearchService,
        ILogger<PersonalSearchController> logger)
    {
        _persSearchService = persSearchService;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpPost("getpersonaldata-collect-byparam")]
    public async Task<ResponseNotification> GetPersonalDataByParam([FromBody] PersonalDataRequestDTO personalReqDTO)
    {
        try
        {
            var personalData = await _persSearchService.GetPersonalDataByParamAsync(personalReqDTO);

            if (!personalData.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", personalData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during personal data");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [AllowAnonymous]
    [HttpPost("getpersonaldatapht-collect-byparam")]
    public async Task<IActionResult> GetPersonalDataPhtByParam([FromBody] PersonalDataPhtRequestDTO personalReqDTO)
    {
        try
        {
            var personalDataPht = await _persSearchService.GetPersonalDataPhtByParamAsync(personalReqDTO);

            if (!personalDataPht.Any())
                return NotFound();

            return File(personalDataPht.First().Photo, "image/jpeg");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during personal data photo");
            return StatusCode(500, new { Error = $"Error personal data photo: {ex.Message}" });
        }
    }

    //[RequestTimeout(300000)] // 5 minutes in milliseconds
    [HttpPost("getpersonalsearch-collect-byparam")]
    public async Task<ResponseNotification> GetPersonalSearchByParam([FromBody] PersonalSearchRequestDTO personalReqDTO)
    {
        try
        {
            var personalSearch = await _persSearchService.GetPersonalSearchByParamAsync(personalReqDTO);

            if (!personalSearch.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", personalSearch);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during personal search");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }

    }

    [HttpPost("personalsearch-export-excel")]
    public async Task<IActionResult> PersonalSearchExportExcel([FromBody] PersonalSearchFileRequestDTO perSearchReqDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _persSearchService.PersonalSearchExportExcelAsync(workbook, perSearchReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PersonalSearch.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during personal search export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}