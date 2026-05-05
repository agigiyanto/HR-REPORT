namespace HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;

public class HRISNonLoginHistoryFileRequestDTO
{
    public IEnumerable<HRISNonLoginHistoryDTO>? DocumentFiles { get; set; }
}