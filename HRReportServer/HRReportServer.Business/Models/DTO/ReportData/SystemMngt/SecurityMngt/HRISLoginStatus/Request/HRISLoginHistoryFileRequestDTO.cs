namespace HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;

public class HRISLoginHistoryFileRequestDTO
{
    public IEnumerable<HRISLoginHistoryDTO>? DocumentFiles { get; set; }
}