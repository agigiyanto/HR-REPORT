using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;

public class AbsenteeismRepEmpFileRequestDTO
{
    [MaxLength(100)]
    public string WorkStatus { get; set; }

    public IEnumerable<AbsenteeismReportEmpDTO>? DocumentFiles { get; set; }
}