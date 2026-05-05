using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;

namespace HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;

public interface IUnitOfWorkDp
{
    #region WorkfAdmin
    #region HRInfo
    IPersonalSearchRepository PersonalSearchRepository { get; }
    #endregion

    #region Retirement
    IRetirementSummaryRepository RetirementSummaryRepository { get; }
    #endregion
    #endregion

    #region TimeLabor
    #region DailyWorkTime
    IUserRepository UserRepository { get; }
    IAbsentNoReasonRepository AbsentNoReasonRepository { get; }
    IPunchTimeCalcErrorRepository PunchTimeCalcErrorRepository { get; }
    ITimeCardViewRepository TimeCardViewRepository { get; }
    IAbnormalPunchTimeRepository AbnormalPunchTimeRepository { get; }
    ISalaryClaimDataRepository SalaryClaimDataRepository { get; }
    #endregion

    #region TLData
    IDailyWorkTimeViewRepository DailyWorkTimeViewRepository { get; }
    IAbsenteeismReportRepository AbsenteeismReportRepository { get; }
    IAbsenteeismSummaryRepository AbsenteeismSummaryRepository { get; }
    ISalaryClaimRecapRepository SalaryClaimRecapRepository { get; }
    IOTSummaryReportRepository OTSummaryReportRepository { get; }
    #endregion
    #endregion

    #region Payroll
    #region PayrollData
    IPayrollRegisterRepository PayrollRegisterRepository { get; }
    #endregion
    #region PayrollReport
    ISalaryByCostctRepository SalaryByCostctRepository { get; }
    ISalaryByDeptRepository SalaryByDeptRepository { get; }
    ISalaryByTeamRepository SalaryByTeamRepository { get; }
    ISeveranceByCostctRepository SeveranceByCostctRepository { get; }
    ISeveranceByDeptRepository SeveranceByDeptRepository { get; }
    ISeveranceByTeamRepository SeveranceByTeamRepository { get; }
    #endregion
    #endregion

    #region System Mngt
    #region Code Mngt
    ICommonCodeRepository CommonCodeRepository { get; }
    #endregion

    #region Security Mngt
    IHRISLoginStatusRepository HRISLoginStatusRepository { get; }
    #endregion
    #endregion
}