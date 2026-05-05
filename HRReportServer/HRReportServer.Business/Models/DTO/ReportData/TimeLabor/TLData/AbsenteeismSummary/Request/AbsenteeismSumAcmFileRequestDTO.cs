namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;

public class AbsenteeismSumAcmFileRequestDTO : AbsenteeismSumRequestDTO
{
    public IEnumerable<AbsenteeismSummaryAcmDTO>? DocumentFiles { get; set; }
}