using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public class SalaryByCostctRepository : ISalaryByCostctRepository
{
    private readonly HRReportDapper _contextDp;

    public SalaryByCostctRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<SalaryByCostctDP>> GetSalaryCostctByParamAsync(PayrollReportRequestDTO payReportReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", payReportReqDTO.ServiceID);
            param.Add("@BranchID", payReportReqDTO.BranchID);
            param.Add("@PPAYYM", payReportReqDTO.Ppayym);
            param.Add("@PayType", payReportReqDTO.PayType);
            param.Add("@Bank", payReportReqDTO.Bank);

            var sqlscript = "dbo.HR_SP_PY_REPORT_SALARY_BY_COSTCT";
            return await conn.QueryAsync<SalaryByCostctDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
        
    }

    public async Task<IEnumerable<SalaryByCostctDP>> GetSalaryCostctTotByParamAsync(PayrollReportRequestDTO payReportReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", payReportReqDTO.ServiceID);
            param.Add("@BranchID", payReportReqDTO.BranchID);
            param.Add("@PPAYYM", payReportReqDTO.Ppayym);
            param.Add("@PayType", payReportReqDTO.PayType);
            param.Add("@Bank", payReportReqDTO.Bank);

            var sqlscript = "dbo.HR_SP_PY_REPORT_SALARY_BY_COSTCT_01";
            return await conn.QueryAsync<SalaryByCostctDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}