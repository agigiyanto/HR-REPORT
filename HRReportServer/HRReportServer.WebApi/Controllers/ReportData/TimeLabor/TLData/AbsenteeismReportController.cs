using System.IO.Compression;
using System.Text.Json;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;
using HRReportServer.Business.RequestHandlers;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.WebApi.Extensions.FilterHandlers;
using Microsoft.AspNetCore.Mvc;

namespace HRReportServer.WebApi.Controllers.ReportData.TimeLabor.TLData;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AbsenteeismReportController : ControllerBase
{
    private readonly IAbsenteeismReportService _absentRepService;
    private readonly ILogger<AbsenteeismReportController> _logger;

    public AbsenteeismReportController(
        IAbsenteeismReportService absentRepService,
        ILogger<AbsenteeismReportController> logger)
    {
        _absentRepService = absentRepService;
        _logger = logger;
    }

    [HttpPost("getabsenteeismreport-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismReportByParam([FromBody] AbsenteeismRepRequestDTO absentRepDTO)
    {
        try
        {
            var absentRep = await _absentRepService.GetAbsenteeismReportByParamAsync(absentRepDTO);

            if (!absentRep.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentRep);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism report");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("getabsenteeismreport01-collect-byperiod")]
    public async Task<ResponseNotification> GetAbsenteeismReportEmpByParam([FromBody] AbsenteeismRepEmpRequestDTO absentRepEmpDTO)
    {
        try
        {
            var absentRepEmp = await _absentRepService.GetAbsenteeismReportEmpByParamAsync(absentRepEmpDTO);

            if (!absentRepEmp.Any())
                return new ResponseNotification(false, StatusCodes.Status404NotFound, "Not Found", null);

            return new ResponseNotification(true, StatusCodes.Status302Found, "Success", absentRepEmp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism report detail");
            return new ResponseNotification(false, StatusCodes.Status500InternalServerError, ex.Message, null);
        }
    }

    [HttpPost("absenteeismreport-export-excel")]
    public async Task<IActionResult> AbsenteeismReportExportExcel() //[FromBody] AbsenteeismRepFileRequestDTO absentRepDTO
    {
        AbsenteeismRepFileRequestDTO? absentRepDTO = new AbsenteeismRepFileRequestDTO { };

        try
        {
            if (Request.Headers.ContentEncoding == "gzip")
            {
                using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
                using var reader = new StreamReader(decompressor);
                var json = await reader.ReadToEndAsync();
                absentRepDTO = JsonSerializer.Deserialize<AbsenteeismRepFileRequestDTO>(json);
            }

            using var workbook = new XLWorkbook();
            await _absentRepService.AbsenteeismReportExportExcelAsync(workbook, absentRepDTO);

            var absentDTO = new AbsenteeismRepEmpRequestDTO();
            absentDTO.ServiceID = absentRepDTO.ServiceID;
            absentDTO.BranchID = absentRepDTO.BranchID;
            absentDTO.PunchDate1 = absentRepDTO.PunchDate1;
            absentDTO.PunchDate2 = absentRepDTO.PunchDate2;
            absentDTO.PersonID = absentRepDTO.PersonID;
            absentDTO.HRStatus = absentRepDTO.HRStatus;

            foreach (var doc in absentRepDTO.DocumentFiles)
            {
                absentDTO.WorkStatus = doc.Work_Status_Nm;
                var list = await _absentRepService.GetAbsenteeismReportEmpByParamAsync(absentDTO);

                var paramDTO = new AbsenteeismRepEmpFileRequestDTO();
                paramDTO.WorkStatus = doc.Work_Status_Nm;
                paramDTO.DocumentFiles = list;
                await _absentRepService.AbsenteeismReportEmpExportExcelAsync(workbook, paramDTO);
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AbsenteeismReport.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism report export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }

    /*[HttpPost("absenteeismreport-export-excel")]
    public async Task<IActionResult> ReceiveData()
    {
        // Cek jika request di-compress
        if (Request.Headers["Content-Encoding"] == "gzip")
        {
            using var decompressor = new GZipStream(Request.Body, CompressionMode.Decompress);
            using var reader = new StreamReader(decompressor);
            var json = await reader.ReadToEndAsync();
            var data = JsonSerializer.Deserialize<AbsenteeismRepFileRequestDTO>(json);
            
            return Ok(new { received = true, size = json.Length });
        }
        
        // Atau gunakan model binding biasa
        // ASP.NET bisa handle otomatis jika client send dengan Content-Encoding: gzip
        return Ok();
    }*/

    /*[HttpPost("absenteeismreport01-export-excel")]
    public async Task<IActionResult> AbsenteeismReportEmpExportExcel([FromBody] AbsenteeismRepEmpFileRequestDTO absentRepEmpDTO)
    {
        try
        {
            using var workbook = new XLWorkbook();
            await _absentRepService.AbsenteeismReportEmpExportExcelAsync(workbook, absentRepEmpDTO);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AbsenteeismReportDetail.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during absenteeism report detail export excel");
            return StatusCode(500, new { Error = $"Error generating Excel: {ex.Message}" });
        }
    }*/
}