using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismSummary;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;

public interface IAbsenteeismSummaryRepository
{
    Task<IEnumerable<AbsenteeismSummaryAcmDP>> GetAbsenteeismSummaryAcmByParamAsync(AbsenteeismSumRequestDTO absentSumDTO);
    Task<IEnumerable<AbsenteeismSummaryAcmDtDP>> GetAbsenteeismSummaryAcmDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO);
    Task<IEnumerable<AbsenteeismSummaryConDP>> GetAbsenteeismSummaryConByParamAsync(AbsenteeismSumRequestDTO absentSumDTO);
    Task<IEnumerable<AbsenteeismSummaryConDtDP>> GetAbsenteeismSummaryConDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO);
}