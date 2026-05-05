using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollData;

namespace HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollData;

public interface IPayrollRegisterRepository
{
    Task<IEnumerable<PayrollRegisterDP>> GetPayrollRegisterByParamAsync(PayrollDataRequestDTO payDataReqDTO);
}