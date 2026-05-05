using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.Payroll.PayrollData;

public class PayrollRegisterRepository : IPayrollRegisterRepository
{
    private readonly HRReportDapper _contextDp;

    public PayrollRegisterRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<PayrollRegisterDP>> GetPayrollRegisterByParamAsync(PayrollDataRequestDTO payDataReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", payDataReqDTO.ServiceID);
            param.Add("@BranchID", payDataReqDTO.BranchID);
            param.Add("@PPAYYM", payDataReqDTO.Ppayym);
            param.Add("@PayType", payDataReqDTO.PayType);
            param.Add("@PayGroup", payDataReqDTO.PayGroup);
            param.Add("@EmpNo", payDataReqDTO.EmpNo);

            var sqlscript = "dbo.HR_SP_PY_DATA_PAYROLL_REGISTER";
            return await conn.QueryAsync<PayrollRegisterDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}