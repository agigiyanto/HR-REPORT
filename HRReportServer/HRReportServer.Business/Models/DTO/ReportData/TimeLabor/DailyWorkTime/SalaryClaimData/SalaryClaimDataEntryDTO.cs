using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;

public class SalaryClaimDataEntryDTO : BasicEntryDTO
{
    public int BranchID { get; set; }
    public string SC_Period { get; set; }
    public IEnumerable<SalaryClaimDataEntry01DTO> SalaryClaim01 { get; set; }
}