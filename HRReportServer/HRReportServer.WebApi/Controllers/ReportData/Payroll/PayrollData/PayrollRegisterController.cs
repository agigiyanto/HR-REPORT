using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.Payroll.PayrollData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PayrollRegisterController : ControllerBase
{
    private readonly IPayrollRegisterService _payRegisService;
    private readonly ILogger<PayrollRegisterController> _logger;

    public PayrollRegisterController(
        IPayrollRegisterService payRegisService,
        ILogger<PayrollRegisterController> logger)
    {
        _payRegisService = payRegisService;
        _logger = logger;
    }

    [HttpPost("getpayrollregister-collect-byperiod")]
    public async Task<ResponseNotification> GetPayrollRegisterByParam([FromBody] PayrollDataRequestDTO payDataReqDTO)
    {
        try
        {
            var payRegis = await _payRegisService.GetPayrollRegisterByParamAsync(payDataReqDTO);

            if (!payRegis.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", payRegis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during payroll register");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("payrollregister-export-excel")]
    public async Task<IActionResult> PayrollRegisterExportExcel([FromBody] PayrollRegisterFileRequestDTO payRegisReqDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _payRegisService.PayrollRegisterExportExcelAsync(workbook, payRegisReqDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PayrollRegister.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during payroll register export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}