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
public class SeveranceByDeptController : ControllerBase
{
    private readonly ISeveranceByDeptService _sevByDeptService;
    private readonly ISeveranceByTeamService _sevByTeamService;
    private readonly ILogger<SeveranceByDeptController> _logger;

    public SeveranceByDeptController(
        ISeveranceByDeptService sevByDeptService,
        ISeveranceByTeamService sevByTeamService,
        ILogger<SeveranceByDeptController> logger)
    {
        _sevByDeptService = sevByDeptService;
        _sevByTeamService = sevByTeamService;
        _logger = logger;
    }

    [HttpPost("getseverancedept-collect-byperiod")]
    public async Task<ResponseNotification> GetSeveranceDeptByParam([FromBody] SeveranceRequestDTO sevReportReqDTO)
    {
        try
        {
            var sevDept = await _sevByDeptService.GetSeveranceDeptByParamAsync(sevReportReqDTO);

            if (!sevDept.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", sevDept);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by dept");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getseveranceteam-collect-byperiod")]
    public async Task<ResponseNotification> GetSeveranceTeamByParam([FromBody] SeveranceRequestDTO sevReportReqDTO)
    {
        try
        {
            var sevTeam = await _sevByTeamService.GetSeveranceTeamByParamAsync(sevReportReqDTO);

            if (!sevTeam.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", sevTeam);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by team");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("severancedept-export-excel")]
    public async Task<IActionResult> SeveranceDeptExportExcel([FromBody] SeveranceByDeptFileRequestDTO sevByDeptReqDTO)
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
            bankName = bankData.FirstOrDefault(x => x.Key == sevByDeptReqDTO.Bank).Value;
            await _sevByDeptService.SeveranceDeptExportExcelAsync(workbook, sevByDeptReqDTO, bankName);

            if (sevByDeptReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _sevByDeptService.MapSeveranceDeptByParamAsync(
                        sevByDeptReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    sevByDeptReqDTO.DocumentFiles = list;
                    await _sevByDeptService.SeveranceDeptExportExcelAsync(workbook, sevByDeptReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SeveranceReportByDept.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by dept export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("severanceteam-export-excel")]
    public async Task<IActionResult> SeveranceTeamExportExcel([FromBody] SeveranceByTeamFileRequestDTO sevByTeamReqDTO)
    {
        using var workbook = new XLWorkbook();
        string bankName = "";

        try
        {
            Dictionary<int, string> bankData = new Dictionary<int, string> { { 0, "Severance Report By Team" } };
            bankName = bankData.FirstOrDefault(x => x.Key == sevByTeamReqDTO.Bank).Value;
            await _sevByTeamService.SeveranceTeamExportExcelAsync(workbook, sevByTeamReqDTO, bankName);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SeveranceReportByTeam.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by team export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    /*[HttpPost("severanceteam-export-excel")]
    public async Task<IActionResult> SeveranceTeamExportExcel([FromBody] SeveranceByTeamFileRequestDTO sevByTeamReqDTO)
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
            bankName = bankData.FirstOrDefault(x => x.Key == sevByTeamReqDTO.Bank).Value;
            await _sevByTeamService.SeveranceTeamExportExcelAsync(workbook, sevByTeamReqDTO, bankName);

            if (sevByTeamReqDTO.Bank == 0)
            {
                foreach (var bank in bankData.Where(x => x.Key != 0))
                {
                    var list = await _sevByTeamService.MapSeveranceTeamByParamAsync(
                        sevByTeamReqDTO, bank.Key.ToString());

                    bankName = bank.Value;
                    sevByTeamReqDTO.DocumentFiles = list;
                    await _sevByTeamService.SeveranceTeamExportExcelAsync(workbook, sevByTeamReqDTO, bankName);
                }
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SeveranceReportByTeam.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during severance by team export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }*/
}