namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;

public class RetirementSumClassFileRequestDTO : RetirementSumRequestDTO
{
    public IEnumerable<RetirementSummaryClassDTO>? DocumentFiles { get; set; }
}