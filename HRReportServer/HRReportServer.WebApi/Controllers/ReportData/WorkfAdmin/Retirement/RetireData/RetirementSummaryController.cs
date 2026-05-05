using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.WorkfAdmin.Retirement.RetireData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RetirementSummaryController : ControllerBase
{
    private readonly IRetirementSummaryService _retireSumService;
    private readonly ILogger<RetirementSummaryController> _logger;

    public RetirementSummaryController(
        IRetirementSummaryService retireSumService,
        ILogger<RetirementSummaryController> logger)
    {
        _retireSumService = retireSumService;
        _logger = logger;
    }

    [HttpPost("getretirementsummaryclass-collect-byperiod")]
    public async Task<ResponseNotification> GetRetirementSummaryClassByParam([FromBody] RetirementSumRequestDTO retireSumDTO)
    {
        try
        {
            var retSumClass = await _retireSumService.GetRetirementSummaryClassByParamAsync(retireSumDTO);

            if (!retSumClass.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", retSumClass);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary classification");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getretirementsummaryclass01-collect-byperiod")]
    public async Task<ResponseNotification> GetRetirementSummaryClassEmpByParam([FromBody] RetirementSumClassEmpRequestDTO retireSumClassEmpDTO)
    {
        try
        {
            var retSumClassEmp = await _retireSumService.GetRetirementSummaryClassEmpByParamAsync(retireSumClassEmpDTO);

            if (!retSumClassEmp.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", retSumClassEmp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary classification employee");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getretirementsummaryorg-collect-byperiod")]
    public async Task<ResponseNotification> GetRetirementSummaryOrgByParam([FromBody] RetirementSumOrgRequestDTO retireSumOrgDTO)
    {
        try
        {
            var retSumOrg = await _retireSumService.GetRetirementSummaryOrgByParamAsync(retireSumOrgDTO);

            if (!retSumOrg.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", retSumOrg);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary organization");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getretirementsummaryorg01-collect-byperiod")]
    public async Task<ResponseNotification> GetRetirementSummaryOrgEmpByParam([FromBody] RetirementSumOrgEmpRequestDTO retireSumOrgEmpDTO)
    {
        try
        {
            var retSumOrgEmp = await _retireSumService.GetRetirementSummaryOrgEmpByParamAsync(retireSumOrgEmpDTO);

            if (!retSumOrgEmp.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", retSumOrgEmp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary organization employee");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("retirementsummaryclass-export-excel")]
    public async Task<IActionResult> RetirementSummaryClassExportExcel()
    {
        RetirementSumClassFileRequestDTO? retireSumClassDTO = new RetirementSumClassFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                retireSumClassDTO = JsonSerializer.Deserialize<RetirementSumClassFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _retireSumService.RetirementSummaryClassExportExcelAsync(workbook, retireSumClassDTO);

            var retireSumDTO = new RetirementSumClassEmpRequestDTO();
            retireSumDTO.ServiceID = retireSumClassDTO.ServiceID;
            retireSumDTO.BranchID = retireSumClassDTO.BranchID;
            retireSumDTO.RetireDate1 = retireSumClassDTO.RetireDate1;
            retireSumDTO.RetireDate2 = retireSumClassDTO.RetireDate2;
            retireSumDTO.PersonID = retireSumClassDTO.PersonID;
            retireSumDTO.Rsn_Code = 0;
            var list = await _retireSumService.GetRetirementSummaryClassEmpByParamAsync(retireSumDTO);

            var paramDTO = new RetirementSumClassEmpFileRequestDTO();
            paramDTO.DocumentFiles = list;
            await _retireSumService.RetirementSummaryClassEmpExportExcelAsync(workbook, paramDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            //_retireSumService.RetirementSummaryClassExportExcel1Async(stream, retireSumClassDTO);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RetirementSummaryClass.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary classification export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("retirementsummaryorg-export-excel")]
    public async Task<IActionResult> RetirementSummaryOrgExportExcel()
    {
        RetirementSumOrgFileRequestDTO? retireSumOrgDTO = new RetirementSumOrgFileRequestDTO();

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                retireSumOrgDTO = JsonSerializer.Deserialize<RetirementSumOrgFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _retireSumService.RetirementSummaryOrgExportExcelAsync(workbook, retireSumOrgDTO);

            var retireSumDTO = new RetirementSumOrgEmpRequestDTO();
            retireSumDTO.ServiceID = retireSumOrgDTO.ServiceID;
            retireSumDTO.BranchID = retireSumOrgDTO.BranchID;
            retireSumDTO.RetireDate1 = retireSumOrgDTO.RetireDate1;
            retireSumDTO.RetireDate2 = retireSumOrgDTO.RetireDate2;
            retireSumDTO.PersonID = retireSumOrgDTO.PersonID;
            retireSumDTO.RetireCode = retireSumOrgDTO.RetireCode; 
            retireSumDTO.OrgCode = "0";
            var list = await _retireSumService.GetRetirementSummaryOrgEmpByParamAsync(retireSumDTO);

            var paramDTO = new RetirementSumOrgEmpFileRequestDTO();
            paramDTO.DocumentFiles = list;
            await _retireSumService.RetirementSummaryOrgEmpExportExcelAsync(workbook, paramDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "RetirementSummaryOrg.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during retirement summary organization export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}