using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismReport;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;

public interface IAbsenteeismReportRepository
{
    Task<IEnumerable<AbsenteeismReportDP>> GetAbsenteeismReportByParamAsync(AbsenteeismRepRequestDTO absentRepDTO);
    Task<IEnumerable<AbsenteeismReportEmpDP>> GetAbsenteeismReportEmpByParamAsync(AbsenteeismRepEmpRequestDTO absentRepEmpDTO);
}