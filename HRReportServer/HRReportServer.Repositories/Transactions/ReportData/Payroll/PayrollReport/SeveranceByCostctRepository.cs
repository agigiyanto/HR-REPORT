using System.Data;
using Dapper;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Repositories.Contexts.Dapper;

namespace HRReportServer.Repositories.Transactions.ReportData.Payroll.PayrollReport;

public class SeveranceByCostctRepository : ISeveranceByCostctRepository
{
    private readonly HRReportDapper _contextDp;

    public SeveranceByCostctRepository(HRReportDapper contextDp)
    {
        _contextDp = contextDp;
    }

    public async Task<IEnumerable<SeveranceByCostctDP>> GetSeveranceCostctByParamAsync(SeveranceRequestDTO sevReportReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", sevReportReqDTO.ServiceID);
            param.Add("@BranchID", sevReportReqDTO.BranchID);
            param.Add("@PersonID", sevReportReqDTO.PersonID);
            param.Add("@PPAYYM", sevReportReqDTO.Ppayym);
            param.Add("@Bank", sevReportReqDTO.Bank == "0" ? "" : sevReportReqDTO.Bank);

            var sqlscript = "dbo.HR_SP_PY_REPORT_SEVERANCE_BY_COSTCT";
            return await conn.QueryAsync<SeveranceByCostctDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }

    public async Task<IEnumerable<SeveranceByCostctDP>> GetSeveranceCostctTotByParamAsync(SeveranceRequestDTO sevReportReqDTO)
    {
        using (var conn = _contextDp.HRReportConnection())
        {
            var param = new DynamicParameters();
            param.Add("@ServiceID", sevReportReqDTO.ServiceID);
            param.Add("@BranchID", sevReportReqDTO.BranchID);
            param.Add("@PersonID", sevReportReqDTO.PersonID);
            param.Add("@PPAYYM", sevReportReqDTO.Ppayym);
            param.Add("@Bank", sevReportReqDTO.Bank == "0" ? "" : sevReportReqDTO.Bank);

            var sqlscript = "dbo.HR_SP_PY_REPORT_SEVERANCE_BY_COSTCT_01";
            return await conn.QueryAsync<SeveranceByCostctDP>(
                sqlscript,
                param,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 300
            );
        }
    }
}