namespace HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;

public class HRISNeverLoggedInFileRequestDTO
{
    public IEnumerable<HRISNeverLoggedInDTO>? DocumentFiles { get; set; }
}