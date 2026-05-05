namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;

public class SalaryClaimDataFileRequestDTO : SalaryClaimDataRequestDTO
{
    public IEnumerable<SalaryClaimDataDTO>? DocumentFiles { get; set; }
}