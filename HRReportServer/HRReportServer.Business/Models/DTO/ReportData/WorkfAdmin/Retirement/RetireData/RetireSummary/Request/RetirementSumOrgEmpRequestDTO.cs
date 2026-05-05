using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;

public class RetirementSumOrgEmpRequestDTO : RetirementSumRequestDTO
{
    [MaxLength(5)]
    public string RetireCode { get; set; }

    [MaxLength(50)]
    public string OrgCode { get; set; }
}