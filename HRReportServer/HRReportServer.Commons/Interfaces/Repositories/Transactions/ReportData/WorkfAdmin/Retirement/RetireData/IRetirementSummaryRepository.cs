using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;
using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;

public interface IRetirementSummaryRepository
{
    Task<IEnumerable<RetirementSummaryClassDP>> GetRetirementSummaryClassByParamAsync(RetirementSumRequestDTO retireSumDTO);
    Task<IEnumerable<RetirementSummaryClassEmpDP>> GetRetirementSummaryClassEmpByParamAsync(RetirementSumClassEmpRequestDTO retireSumDTO);
    Task<IEnumerable<RetirementSummaryOrgDP>> GetRetirementSummaryOrgByParamAsync(RetirementSumOrgRequestDTO retireSumOrgDTO);
    Task<IEnumerable<RetirementSummaryOrgEmpDP>> GetRetirementSummaryOrgEmpByParamAsync(RetirementSumOrgEmpRequestDTO retireSumOrgDTO);
}