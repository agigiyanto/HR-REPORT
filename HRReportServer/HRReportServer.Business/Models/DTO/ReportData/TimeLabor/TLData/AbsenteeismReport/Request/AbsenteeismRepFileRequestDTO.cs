namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;

public class AbsenteeismRepFileRequestDTO : AbsenteeismRepRequestDTO
{
    public IEnumerable<AbsenteeismReportDTO>? DocumentFiles { get; set; }
}