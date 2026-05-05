using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OTSummaryReportController : ControllerBase
{
    private readonly IOTSummaryReportService _otSumRepService;
    private readonly ILogger<OTSummaryReportController> _logger;

    public OTSummaryReportController(
        IOTSummaryReportService otSumRepService,
        ILogger<OTSummaryReportController> logger)
    {
        _otSumRepService = otSumRepService;
        _logger = logger;
    }

    [HttpPost("getotsummaryreportemp-collect-byperiod")]
    public async Task<ResponseNotification> GetOTSummaryReportEmpByParam([FromBody] OTSummaryReportEmpRequestDTO otSumEmpDTO)
    {
        try
        {
            var otSumEmp = await _otSumRepService.GetOTSummaryReportEmpByParamAsync(otSumEmpDTO);

            if (!otSumEmp.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", otSumEmp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by employee");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getotsummaryreportdept-collect-byperiod")]
    public async Task<ResponseNotification> GetOTSummaryReportDeptByParam([FromBody] OTSummaryReportRequestDTO otSumRepDTO)
    {
        try
        {
            var otSumDept = await _otSumRepService.GetOTSummaryReportDeptByParamAsync(otSumRepDTO);

            if (!otSumDept.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", otSumDept);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by department");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getotsummaryreportorg-collect-byperiod")]
    public async Task<ResponseNotification> GetOTSummaryReportOrgByParam([FromBody] OTSummaryReportRequestDTO otSumRepDTO)
    {
        try
        {
            var otSumOrg = await _otSumRepService.GetOTSummaryReportOrgByParamAsync(otSumRepDTO);

            if (!otSumOrg.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", otSumOrg);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by organization");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("otsummaryreportemp-export-excel")]
    public async Task<IActionResult> OTSummaryReportEmpExportExcel([FromBody] OTSummaryReportEmpFileRequestDTO otSumEmpDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _otSumRepService.OTSummaryReportEmpExportExcelAsync(workbook, otSumEmpDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTSummaryReportEmp.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by employee export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("otsummaryreportdept-export-excel")]
    public async Task<IActionResult> OTSummaryReportDeptExportExcel([FromBody] OTSummaryReportDeptFileRequestDTO otSumDeptDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _otSumRepService.OTSummaryReportDeptExportExcelAsync(workbook, otSumDeptDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTSummaryReportDept.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by department export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("otsummaryreportorg-export-excel")]
    public async Task<IActionResult> OTSummaryReportOrgExportExcel([FromBody] OTSummaryReportOrgFileRequestDTO otSumOrgDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _otSumRepService.OTSummaryReportOrgExportExcelAsync(workbook, otSumOrgDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "OTSummaryReportOrg.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during overtime summary report by organization export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}