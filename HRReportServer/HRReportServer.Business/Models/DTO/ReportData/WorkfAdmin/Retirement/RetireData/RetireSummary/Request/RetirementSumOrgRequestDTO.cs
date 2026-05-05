using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;

public class RetirementSumOrgRequestDTO : RetirementSumRequestDTO
{
    [MaxLength(5)]
    public string RetireCode { get; set; }
}