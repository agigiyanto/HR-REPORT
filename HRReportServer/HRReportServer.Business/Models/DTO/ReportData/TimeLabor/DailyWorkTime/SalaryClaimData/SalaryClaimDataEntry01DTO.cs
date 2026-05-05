namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;

public class SalaryClaimDataEntry01DTO
{
    public DateTime SC_Date { get; set; }
    public string EmpID { get; set; }
    public decimal? Nominal { get; set; }
    public string SCType { get; set; }
    public string Description { get; set; }
    public string Note { get; set; }
    public bool IsSuspend { get; set; }
}