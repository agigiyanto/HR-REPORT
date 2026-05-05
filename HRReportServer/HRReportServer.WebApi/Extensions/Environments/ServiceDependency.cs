using HRReportServer.Commons.Interfaces.Repositories.Transactions.Administration;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.BasicSetting;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.MasterData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Commons.Interfaces.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.Commons.Interfaces.Repositories.Unity;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.Administration;
using HRReportServer.Commons.Interfaces.Services.BasicSetting;
using HRReportServer.Commons.Interfaces.Services.MasterData;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollData;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;
using HRReportServer.Commons.Interfaces.Services.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.Repositories.Contexts;
using HRReportServer.Repositories.Contexts.Dapper;
using HRReportServer.Repositories.Transactions.Administration;
using HRReportServer.Repositories.Transactions.BasicSetting;
using HRReportServer.Repositories.Transactions.MasterData;
using HRReportServer.Repositories.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Repositories.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Repositories.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Repositories.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Repositories.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Repositories.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Repositories.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;
using HRReportServer.Repositories.Unity;
using HRReportServer.Repositories.Unity.Dapper;
using HRReportServer.Services.Services;
using HRReportServer.Services.Services.Interface;
using HRReportServer.Services.Transactions.Administration;
using HRReportServer.Services.Transactions.BasicSetting;
using HRReportServer.Services.Transactions.MasterData;
using HRReportServer.Services.Transactions.ReportData.Payroll.PayrollData;
using HRReportServer.Services.Transactions.ReportData.Payroll.PayrollReport;
using HRReportServer.Services.Transactions.ReportData.SystemMngt.SecurityMngt;
using HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;
using HRReportServer.Services.Transactions.ReportData.WorkfAdmin.HRInfo;
using HRReportServer.Services.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;

namespace HRReportServer.WebApi.Extensions.Environments;

public static class ServiceDependency
{
    public static void AddServicesDependencies(this IServiceCollection services)
    {
        #region AddSingleton  
        services.AddSingleton<IJWTManager, JWTManager>();
        #endregion

        #region AddScoped
        services.AddScoped<HRReportContext>();
        services.AddSingleton<HRReportDapper>();

        #region UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUnitOfWorkDp, UnitOfWorkDp>();
        #endregion
        #endregion

        #region AddTransient
        #region Repository
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<IBranchRepository, BranchRepository>();

        services.AddTransient<IPersonalSearchRepository, PersonalSearchRepository>();
        services.AddTransient<IRetirementSummaryRepository, RetirementSummaryRepository>();

        services.AddTransient<IAbsentNoReasonRepository, AbsentNoReasonRepository>();
        services.AddTransient<IPunchTimeCalcErrorRepository, PunchTimeCalcErrorRepository>();
        services.AddTransient<ITimeCardViewRepository, TimeCardViewRepository>();
        services.AddTransient<IAbnormalPunchTimeRepository, AbnormalPunchTimeRepository>();
        services.AddTransient<ISalaryClaimDataRepository, SalaryClaimDataRepository>();
        services.AddTransient<IDailyWorkTimeViewRepository, DailyWorkTimeViewRepository>();
        services.AddTransient<IAbsenteeismReportRepository, AbsenteeismReportRepository>();
        services.AddTransient<IAbsenteeismSummaryRepository, AbsenteeismSummaryRepository>();
        services.AddTransient<ISalaryClaimRecapRepository, SalaryClaimRecapRepository>();
        services.AddTransient<IOTSummaryReportRepository, OTSummaryReportRepository>();

        services.AddTransient<IPayrollRegisterRepository, PayrollRegisterRepository>();

        services.AddTransient<ISalaryByDeptRepository, SalaryByDeptRepository>();
        services.AddTransient<ISalaryByTeamRepository, SalaryByTeamRepository>();
        services.AddTransient<ISalaryByCostctRepository, SalaryByCostctRepository>();
        services.AddTransient<ISeveranceByDeptRepository, SeveranceByDeptRepository>();
        services.AddTransient<ISeveranceByTeamRepository, SeveranceByTeamRepository>();
        services.AddTransient<ISeveranceByCostctRepository, SeveranceByCostctRepository>();

        services.AddTransient<ICommonCodeRepository, CommonCodeRepository>();
        services.AddTransient<IHRISLoginStatusRepository, HRISLoginStatusRepository>();
        #endregion

        #region Service
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IBranchService, BranchService>();

        services.AddTransient<IPersonalSearchService, PersonalSearchService>();
        services.AddTransient<IRetirementSummaryService, RetirementSummaryService>();

        services.AddTransient<IAbsentNoReasonService, AbsentNoReasonService>();
        services.AddTransient<IPunchTimeCalcErrorService, PunchTimeCalcErrorService>();
        services.AddTransient<ITimeCardViewService, TimeCardViewService>();
        services.AddTransient<IAbnormalPunchTimeService, AbnormalPunchTimeService>();
        services.AddTransient<ISalaryClaimDataService, SalaryClaimDataService>();
        services.AddTransient<ITLPersonalSearchService, TLPersonalSearchService>();
        services.AddTransient<IDailyWorkTimeViewService, DailyWorkTimeViewService>();
        services.AddTransient<IAbsenteeismReportService, AbsenteeismReportService>();
        services.AddTransient<IAbsenteeismSummaryService, AbsenteeismSummaryService>();
        services.AddTransient<ISalaryClaimRecapService, SalaryClaimRecapService>();
        services.AddTransient<IOTSummaryReportService, OTSummaryReportService>();

        services.AddTransient<IPayrollRegisterService, PayrollRegisterService>();

        services.AddTransient<ISalaryByDeptService, SalaryByDeptService>();
        services.AddTransient<ISalaryByTeamService, SalaryByTeamService>();
        services.AddTransient<ISalaryByCostctService, SalaryByCostctService>();
        services.AddTransient<ISeveranceByDeptService, SeveranceByDeptService>();
        services.AddTransient<ISeveranceByTeamService, SeveranceByTeamService>();
        services.AddTransient<ISeveranceByCostctService, SeveranceByCostctService>();

        services.AddTransient<ICommonCodeService, CommonCodeService>();
        services.AddTransient<IHRISLoginStatusService, HRISLoginStatusService>();
        #endregion
        #endregion
    }
}