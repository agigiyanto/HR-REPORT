using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.SalaryClaimRecap;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;

public interface ISalaryClaimRecapRepository
{
    Task<IEnumerable<SalaryClaimRecapDP>> GetSalaryClaimRecapByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO);
    Task<IEnumerable<SalaryClaimRecapTotDP>> GetSalaryClaimRecapTotByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO);
}