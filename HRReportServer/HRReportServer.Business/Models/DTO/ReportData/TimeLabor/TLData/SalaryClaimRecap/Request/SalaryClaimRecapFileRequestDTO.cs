namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;

public class SalaryClaimRecapFileRequestDTO : SalaryClaimRecapRequestDTO
{
    public IEnumerable<SalaryClaimRecapDTO>? DocumentFiles { get; set; }
    public IEnumerable<SalaryClaimRecapTotDTO>? DocumentFilesTot { get; set; }
}