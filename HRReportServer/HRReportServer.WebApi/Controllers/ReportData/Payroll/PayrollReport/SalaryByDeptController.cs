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
public class SalaryByDeptController : ControllerBase
{
    private readonly ISalaryByDeptService _salaryByDeptService;
    private readonly ISalaryByTeamService _salaryByTeamService;
    private readonly ILogger<SalaryByDeptController> _logger;

    public SalaryByDeptController(
        ISalaryByDeptService salaryByDeptService,
        ISalaryByTeamService salaryByTeamService,
        ILogger<SalaryByDeptController> logger)
    {
        _salaryByDeptService = salaryByDeptService;
        _salaryByTeamService = salaryByTeamService;
        _logger = logger;
    }

    [HttpPost("getsalarydept-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryDeptByParam([FromBody] PayrollReportRequestDTO payReportReqDTO)
    {
        try
        {
            var salaryDept = await _salaryByDeptService.GetSalaryDeptByParamAsync(payReportReqDTO);

            if (!salaryDept.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salaryDept);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by dept");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getsalaryteam-collect-byperiod")]
    public async Task<ResponseNotification> GetSalaryTeamByParam([FromBody] PayrollReportRequestDTO payReportReqDTO)
    {
        try
        {
            var salaryTeam = await _salaryByTeamService.GetSalaryTeamByParamAsync(payReportReqDTO);

            if (!salaryTeam.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", salaryTeam);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by team");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("salarydept-export-excel")]
    public async Task<IActionResult> SalaryDeptExportExcel([FromBody] SalaryByDeptFileRequestDTO salByDeptReqDTO)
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
            bankName = bankData.FirstOrDefault(x => x.Key == salByDeptReqDTO.Bank).Value;
            await _salaryByDeptService.SalaryDeptExportExcelAsync(workbook, salByDeptReqDTO, bankName);

            if (salByDeptReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _salaryByDeptService.MapSalaryDeptByParamAsync(
                        salByDeptReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    salByDeptReqDTO.DocumentFiles = list;
                    await _salaryByDeptService.SalaryDeptExportExcelAsync(workbook, salByDeptReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryReportByDept.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by dept export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("salaryteam-export-excel")]
    public async Task<IActionResult> SalaryTeamExportExcel([FromBody] SalaryByTeamFileRequestDTO salByTeamReqDTO)
    {
        using var workbook = new XLWorkbook();
        string bankName = "";

        try
        {
            Dictionary<int, string> bankData = new Dictionary<int, string> { { 0, "Salary Report By Team" } };
            bankName = bankData.FirstOrDefault(x => x.Key == salByTeamReqDTO.Bank).Value;

            foreach (var bank in bankData)
            {
                var list = await _salaryByTeamService.MapSalaryTeamByParamAsync(
                        salByTeamReqDTO, bank.Key.ToString());

                salByTeamReqDTO.DocumentFiles = list;
                await _salaryByTeamService.SalaryTeamExportExcelAsync(workbook, salByTeamReqDTO, bankName);
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryReportByTeam.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by team export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    /*[HttpPost("salaryteam-export-excel")]
    public async Task<IActionResult> SalaryTeamExportExcel([FromBody] SalaryByTeamFileRequestDTO salByTeamReqDTO)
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
            bankName = bankData.FirstOrDefault(x => x.Key == salByTeamReqDTO.Bank).Value;
            await _salaryByTeamService.SalaryTeamExportExcelAsync(workbook, salByTeamReqDTO, bankName);

            if (salByTeamReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _salaryByTeamService.MapSalaryTeamByParamAsync(
                        salByTeamReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    salByTeamReqDTO.DocumentFiles = list;
                    await _salaryByTeamService.SalaryTeamExportExcelAsync(workbook, salByTeamReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryReportByTeam.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during salary by team export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }*/
}