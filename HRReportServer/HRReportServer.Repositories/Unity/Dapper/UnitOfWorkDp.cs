using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;

namespace HRReportServer.Repositories.Unity.Dapper;

public class UnitOfWorkDp : IUnitOfWorkDp
{
    public UnitOfWorkDp(
        IUserRepository userRepository,
        IPersonalSearchRepository personalSearchRepository,
        IRetirementSummaryRepository retirementSummaryRepository,
        IAbsentNoReasonRepository absentNoReasonRepository,
        IPunchTimeCalcErrorRepository punchTimeCalcErrorRepository,
        ITimeCardViewRepository timeCardViewRepository,
        IAbnormalPunchTimeRepository abnormalPunchTimeRepository,
        ISalaryClaimDataRepository salaryClaimDataRepository,
        IDailyWorkTimeViewRepository dailyWorkTimeViewRepository,
        IAbsenteeismReportRepository absenteeismReportRepository,
        IAbsenteeismSummaryRepository absenteeismSummaryRepository,
        ISalaryClaimRecapRepository salaryClaimRecapRepository,
        IOTSummaryReportRepository otSummaryReportRepository,
        IPayrollRegisterRepository payrollRegisterRepository,
        ISalaryByCostctRepository salaryByCostctRepository,
        ISalaryByDeptRepository salaryByDeptRepository,
        ISalaryByTeamRepository salaryByTeamRepository,
        ISeveranceByCostctRepository severanceByCostctRepository,
        ISeveranceByDeptRepository severanceByDeptRepository,
        ISeveranceByTeamRepository severanceByTeamRepository,
        IHRISLoginStatusRepository hrisLoginStatusRepository,
        ICommonCodeRepository commonCodeRepository)
    {
        UserRepository = userRepository;
        PersonalSearchRepository = personalSearchRepository;
        RetirementSummaryRepository = retirementSummaryRepository;
        AbsentNoReasonRepository = absentNoReasonRepository;
        PunchTimeCalcErrorRepository = punchTimeCalcErrorRepository;
        TimeCardViewRepository = timeCardViewRepository;
        AbnormalPunchTimeRepository = abnormalPunchTimeRepository;
        SalaryClaimDataRepository = salaryClaimDataRepository;
        DailyWorkTimeViewRepository = dailyWorkTimeViewRepository;
        AbsenteeismReportRepository = absenteeismReportRepository;
        AbsenteeismSummaryRepository = absenteeismSummaryRepository;
        SalaryClaimRecapRepository = salaryClaimRecapRepository;
        OTSummaryReportRepository = otSummaryReportRepository;
        PayrollRegisterRepository = payrollRegisterRepository;
        SalaryByCostctRepository = salaryByCostctRepository;
        SalaryByDeptRepository = salaryByDeptRepository;
        SalaryByTeamRepository = salaryByTeamRepository;
        SeveranceByCostctRepository = severanceByCostctRepository;
        SeveranceByDeptRepository = severanceByDeptRepository;
        SeveranceByTeamRepository = severanceByTeamRepository;
        HRISLoginStatusRepository = hrisLoginStatusRepository;
        CommonCodeRepository = commonCodeRepository;
    }

    #region Administartion
    public IUserRepository UserRepository { get; }
    #endregion
    
    #region WorkfAdmin
    #region HRInfo
    public IPersonalSearchRepository PersonalSearchRepository { get; }
    #endregion

    #region Retirement
    public IRetirementSummaryRepository RetirementSummaryRepository { get; }
    #endregion
    #endregion

    #region TimeLabor
    #region DailyWorkTime
    public IAbsentNoReasonRepository AbsentNoReasonRepository { get; }
    public IPunchTimeCalcErrorRepository PunchTimeCalcErrorRepository { get; }
    public ITimeCardViewRepository TimeCardViewRepository { get; }
    public IAbnormalPunchTimeRepository AbnormalPunchTimeRepository { get; }
    public ISalaryClaimDataRepository SalaryClaimDataRepository { get; }
    #endregion

    #region TLData
    public IDailyWorkTimeViewRepository DailyWorkTimeViewRepository { get; }
    public IAbsenteeismReportRepository AbsenteeismReportRepository { get; }
    public IAbsenteeismSummaryRepository AbsenteeismSummaryRepository { get; }
    public ISalaryClaimRecapRepository SalaryClaimRecapRepository { get; }
    public IOTSummaryReportRepository OTSummaryReportRepository { get; }
    #endregion
    #endregion

    #region Payroll
    #region PayrollData
    public IPayrollRegisterRepository PayrollRegisterRepository { get; }
    #endregion

    #region PayrollReport
    public ISalaryByCostctRepository SalaryByCostctRepository { get; }
    public ISalaryByDeptRepository SalaryByDeptRepository { get; }
    public ISalaryByTeamRepository SalaryByTeamRepository { get; }
    public ISeveranceByCostctRepository SeveranceByCostctRepository { get; }
    public ISeveranceByDeptRepository SeveranceByDeptRepository { get; }
    public ISeveranceByTeamRepository SeveranceByTeamRepository { get; }
    #endregion
    #endregion

    #region System Mngt
    #region Security Mngt
    public ICommonCodeRepository CommonCodeRepository { get; }
    #endregion

    #region Security Mngt
    public IHRISLoginStatusRepository HRISLoginStatusRepository { get; }
    #endregion
    #endregion
}