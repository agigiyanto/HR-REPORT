namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;

public class RetirementSumOrgFileRequestDTO : RetirementSumOrgRequestDTO
{
    public IEnumerable<RetirementSummaryOrgDTO>? DocumentFiles { get; set; }
}