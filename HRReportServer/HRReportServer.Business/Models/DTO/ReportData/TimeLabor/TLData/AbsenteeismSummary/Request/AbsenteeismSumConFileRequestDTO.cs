namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;

public class AbsenteeismSumConFileRequestDTO : AbsenteeismSumRequestDTO
{
    public IEnumerable<AbsenteeismSummaryConDTO>? DocumentFiles { get; set; }
}