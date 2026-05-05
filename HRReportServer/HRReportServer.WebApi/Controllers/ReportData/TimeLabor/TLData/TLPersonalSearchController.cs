using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TLPersonalSearchController : ControllerBase
{
    private readonly ITLPersonalSearchService _tlPersService;
    private readonly ILogger<TLPersonalSearchController> _logger;

    public TLPersonalSearchController(
        ITLPersonalSearchService tlPersService,
        ILogger<TLPersonalSearchController> logger)
    {
        _tlPersService = tlPersService;
        _logger = logger;
    }

    [HttpPost("tlpersonalsearch-export-pdf")]
    public async Task<IActionResult> TLPersonalSearchExportPdf([FromBody] DailyWorkTimeFileRequestDTO workTimeReqDTO)
    {
        try
        {
            var document = await _tlPersService.TLPersonalSearchExportPdfAsync(workTimeReqDTO);
            var content = document.GeneratePdf();
            return File(content, "application/pdf", "TLPersonalSearch.pdf");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error t&l personal search export pdf");
            return StatusCode(500, new { Error = $"Error generating PDF: {ex.Message}" });
        }
    }
}