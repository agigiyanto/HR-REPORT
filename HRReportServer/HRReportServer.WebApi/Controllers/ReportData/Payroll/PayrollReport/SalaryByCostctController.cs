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
public class SalaryByCostctController : ControllerBase
{
    private readonly ISalaryByCostctService _salaryByCostctService;
    private readonly ILogger<SalaryByCostctController> _logger;

    public SalaryByCostctController(
        ISalaryByCostctService salaryByCostctService,
        ILogger<SalaryByCostctController> logger)
    {
        _salaryByCostctService = salaryByCostctService;
        _logger = logger;
    }

    [HttpPost("getsalarycostct-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryCostctByParam(PayrollReportRequestDTO payReportReqDTO)
    {
        try
        {
            var salaryCostct = await _salaryByCostctService.GetSalaryCostctByParamAsync(payReportReqDTO);

            if (!salaryCostct.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salaryCostct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by cost center");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("salarycostct-export-excel")]
    public async Task<IActionResult> SalaryCostctExportExcel([FromBody] SalaryByCostctFileRequestDTO salByCostctReqDTO)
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
            bankName = bankData.FirstOrDefault(x => x.Key == salByCostctReqDTO.Bank).Value;
            await _salaryByCostctService.SalaryCostctExportExcelAsync(workbook, salByCostctReqDTO, bankName);

            if (salByCostctReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _salaryByCostctService.MapSalaryCostctByParamAsync(
                        salByCostctReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    salByCostctReqDTO.DocumentFiles = list;
                    await _salaryByCostctService.SalaryCostctExportExcelAsync(workbook, salByCostctReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryReportByCostct.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by cost center export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}