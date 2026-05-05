using System.Xml.Linq;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;

public interface ISalaryClaimDataRepository
{
    Task<IEnumerable<SalaryClaimDataDP>> GetSalaryClaimDataByParamAsync(SalaryClaimDataRequestDTO salClaReqDTO);
    Task<ValidationDTO> SaveSalaryClaimDataAsync(XElement xmlData);
}