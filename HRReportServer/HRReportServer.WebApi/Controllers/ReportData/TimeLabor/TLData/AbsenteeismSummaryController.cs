using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AbsenteeismSummaryController : ControllerBase
{
    private readonly IAbsenteeismSummaryService _absentSumService;
    private readonly ILogger<AbsenteeismSummaryController> _logger;

    public AbsenteeismSummaryController(
        IAbsenteeismSummaryService absentSumService,
        ILogger<AbsenteeismSummaryController> logger)
    {
        _absentSumService = absentSumService;
        _logger = logger;
    }

    [HttpPost("getabsenteeismsummaryacm-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismSummaryAcmByParam([FromBody] AbsenteeismSumRequestDTO absentSumDTO)
    {
        try
        {
            var absentSum = await _absentSumService.GetAbsenteeismSummaryAcmByParamAsync(absentSumDTO);

            if (!absentSum.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentSum);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary accumulation");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getabsenteeismsummaryacm01-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismSummaryAcmDtByParam([FromBody] AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        try
        {
            var absentSumDt = await _absentSumService.GetAbsenteeismSummaryAcmDtByParamAsync(absentSumDtDTO);

            if (!absentSumDt.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentSumDt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary accumulation detail");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getabsenteeismsummarycon-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismSummaryConByParam([FromBody] AbsenteeismSumRequestDTO absentSumDTO)
    {
        try
        {
            var absentSum = await _absentSumService.GetAbsenteeismSummaryConByParamAsync(absentSumDTO);

            if (!absentSum.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentSum);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary continue");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getabsenteeismsummarycon01-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismSummaryConDtByParam([FromBody] AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        try
        {
            var absentSumDt = await _absentSumService.GetAbsenteeismSummaryConDtByParamAsync(absentSumDtDTO);

            if (!absentSumDt.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentSumDt);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary continue detail");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("absenteeismsummaryacm-export-excel")]
    public async Task<IActionResult> AbsenteeismSummaryAcmExportExcel()
    {
        AbsenteeismSumAcmFileRequestDTO? absentSumAcmDTO = new AbsenteeismSumAcmFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                absentSumAcmDTO = JsonSerializer.Deserialize<AbsenteeismSumAcmFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _absentSumService.AbsenteeismSummaryAcmExportExcelAsync(workbook, absentSumAcmDTO);

            /*var absentSumDtDTO = new AbsenteeismSumDtRequestDTO();
            absentSumDtDTO.ServiceID = absentSumAcmDTO.ServiceID;
            absentSumDtDTO.BranchID = absentSumAcmDTO.BranchID;
            absentSumDtDTO.PunchDate1 = absentSumAcmDTO.PunchDate1;
            absentSumDtDTO.PunchDate2 = absentSumAcmDTO.PunchDate2;
            absentSumDtDTO.PersonID = absentSumAcmDTO.PersonID;
            absentSumDtDTO.Absent = absentSumAcmDTO.Absent;

            foreach (var doc in absentSumAcmDTO.DocumentFiles)
            {
                absentSumDtDTO.EmpNo = doc.EmpNo;
                var list = await _absentSumService.GetAbsenteeismSummaryAcmDtByParamAsync(absentSumDtDTO);

                var paramDTO = new AbsenteeismSumAcmDtFileRequestDTO();
                paramDTO.EmpNo = doc.EmpNo;
                paramDTO.DocumentFiles = list;
                await _absentSumService.AbsenteeismSummaryAcmDtExportExcelAsync(workbook, paramDTO);
            }*/

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AbsenteeismSummaryAcm.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary accumulation export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    [HttpPost("absenteeismsummarycon-export-excel")]
    public async Task<IActionResult> AbsenteeismSummaryConExportExcel()
    {
        AbsenteeismSumConFileRequestDTO? absentSumConDTO = new AbsenteeismSumConFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                absentSumConDTO = JsonSerializer.Deserialize<AbsenteeismSumConFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _absentSumService.AbsenteeismSummaryConExportExcelAsync(workbook, absentSumConDTO);

            /*var absentSumDtDTO = new AbsenteeismSumDtRequestDTO();
            absentSumDtDTO.ServiceID = absentSumConDTO.ServiceID;
            absentSumDtDTO.BranchID = absentSumConDTO.BranchID;
            absentSumDtDTO.PunchDate1 = absentSumConDTO.PunchDate1;
            absentSumDtDTO.PunchDate2 = absentSumConDTO.PunchDate2;
            absentSumDtDTO.PersonID = absentSumConDTO.PersonID;
            absentSumDtDTO.Absent = absentSumConDTO.Absent;

            foreach (var doc in absentSumConDTO.DocumentFiles)
            {
                absentSumDtDTO.EmpNo = doc.EmpNo;
                var list = await _absentSumService.GetAbsenteeismSummaryConDtByParamAsync(absentSumDtDTO);

                var paramDTO = new AbsenteeismSumConDtFileRequestDTO();
                paramDTO.EmpNo = doc.EmpNo;
                paramDTO.DocumentFiles = list;
                await _absentSumService.AbsenteeismSummaryConDtExportExcelAsync(workbook, paramDTO);
            }*/

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AbsenteeismSummaryCon.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism summary continue export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }
}