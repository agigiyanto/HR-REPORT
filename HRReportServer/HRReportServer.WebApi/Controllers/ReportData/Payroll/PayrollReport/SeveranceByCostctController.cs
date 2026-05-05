
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.Payroll.PayrollReport;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SeveranceByCostctController : ControllerBase
{
    private readonly ISeveranceByCostctService _sevByCostctService;
    private readonly ILogger<SeveranceByCostctController> _logger;

    public SeveranceByCostctController(
        ISeveranceByCostctService sevByCostctService,
        ILogger<SeveranceByCostctController> logger)
    {
        _sevByCostctService = sevByCostctService;
        _logger = logger;
    }

    [HttpPost("getseverancecostct-collect-byperiod")]
    public async Task<ResponseNotification> GetSeveranceCostctByParam([FromBody] SeveranceRequestDTO sevReportReqDTO)
    {
        try
        {
            var sevCostct = await _sevByCostctService.GetSeveranceCostctByParamAsync(sevReportReqDTO);

            if (!sevCostct.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", sevCostct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by cost center");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("severancecostct-export-excel")]
    public async Task<IActionResult> SeveranceCostctExportExcel([FromBody] SeveranceByCostctFileRequestDTO sevByCostctReqDTO)
    {
        using var workbook = new XLWorkbook();
        string bankName = "";

        Dictionary<int, string> bankData = new Dictionary<int, string>
        {
            { 0, "All Bank" },
            { 900, "BNI, Bank Negara Indonesia" },
            { 910, "SHB, Bank Shinhan Indonesia" },
        };

        try
        {
            bankName = bankData.FirstOrDefault(x => x.Key == sevByCostctReqDTO.Bank).Value;
            await _sevByCostctService.SeveranceCostctExportExcelAsync(workbook, sevByCostctReqDTO, bankName);

            if (sevByCostctReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _sevByCostctService.MapSeveranceCostctByParamAsync(
                        sevByCostctReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    sevByCostctReqDTO.DocumentFiles = list;
                    await _sevByCostctService.SeveranceCostctExportExcelAsync(workbook, sevByCostctReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SeveranceReportByCostct.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by cost center export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}