using AutoMapper;
using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Business.Models.DTO.BasicSetting;
using HRReportServer.Business.Models.DTO.MasterData;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;
using HRReportServer.Business.Models.Entity.Administration;
using HRReportServer.Business.Models.Entity.BasicSetting;
using HRReportServer.Business.Models.Entity.MasterData;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.Entity.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.Entity.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismReport;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.AbsenteeismSummary;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.DailyWorkTimeView;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.OTSummaryReport;
using HRReportServer.Business.Models.Entity.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;

namespace HRReportServer.Services.Utils;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        #region Administartion
        CreateMap<User, AuthenticateRequestDTO>().ReverseMap();
        CreateMap<User, AuthenticateUserDTO>().ReverseMap();
        CreateMap<User, UserDTO>().ReverseMap();
        #endregion

        #region MasterData
        CreateMap<Branch, BranchDTO>().ReverseMap();
        #endregion

        #region ReportData
        #region WorkfAdmin
        #region HRInfo
        CreateMap<PersonalDataDP, PersonalDataDTO>().ReverseMap();
        CreateMap<PersonalDataPhtDP, PersonalDataPhtDTO>().ReverseMap();
        CreateMap<PersonalSearchDP, PersonalSearchDTO>().ReverseMap();
        #endregion

        #region Retirement
        CreateMap<RetirementSummaryClassDP, RetirementSummaryClassDTO>().ReverseMap();
        CreateMap<RetirementSummaryClassEmpDP, RetirementSummaryClassEmpDTO>().ReverseMap();
        CreateMap<RetirementSummaryOrgDP, RetirementSummaryOrgDTO>().ReverseMap();
        CreateMap<RetirementSummaryOrgEmpDP, RetirementSummaryOrgEmpDTO>().ReverseMap();
        #endregion
        #endregion

        #region TimeLabor
        #region DailyWorktime
        CreateMap<AbsentNoReasonDP, AbsentNoReasonDTO>().ReverseMap();
        CreateMap<PunchTypeErrorDP, PunchTypeErrorDTO>().ReverseMap();
        CreateMap<PunchTypeSkipDP, PunchTypeSkipDTO>().ReverseMap();
        CreateMap<PunchTimeNotCompDP, PunchTimeNotCompDTO>().ReverseMap();
        CreateMap<SchedBeginSameEndTimeDP, SchedBeginSameEndTimeDTO>().ReverseMap();
        CreateMap<SchedEndSameBeginTimeDP, SchedEndSameBeginTimeDTO>().ReverseMap();
        CreateMap<SchedNotFoundDP, SchedNotFoundDTO>().ReverseMap();
        CreateMap<AbnormalFiveteenMinuteDP, AbnormalFiveteenMinuteDTO>().ReverseMap();
        CreateMap<SalaryClaimDataDP, SalaryClaimDataDTO>().ReverseMap();
        #endregion

        #region TLData
        CreateMap<DailyWorkTimeViewDP, DailyWorkTimeViewDTO>().ReverseMap();
        CreateMap<AbsenteeismReportDP, AbsenteeismReportDTO>().ReverseMap();
        CreateMap<AbsenteeismReportEmpDP, AbsenteeismReportEmpDTO>().ReverseMap();
        CreateMap<AbsenteeismSummaryAcmDP, AbsenteeismSummaryAcmDTO>().ReverseMap();
        CreateMap<AbsenteeismSummaryAcmDtDP, AbsenteeismSummaryAcmDtDTO>().ReverseMap();
        CreateMap<AbsenteeismSummaryConDP, AbsenteeismSummaryConDTO>().ReverseMap();
        CreateMap<AbsenteeismSummaryConDtDP, AbsenteeismSummaryConDtDTO>().ReverseMap();
        CreateMap<SalaryClaimRecapDP, SalaryClaimRecapDTO>().ReverseMap();
        CreateMap<SalaryClaimRecapTotDP, SalaryClaimRecapTotDTO>().ReverseMap();
        CreateMap<OTSummaryReportEmpDP, OTSummaryReportEmpDTO>().ReverseMap();
        CreateMap<OTSummaryReportDeptDP, OTSummaryReportDeptDTO>().ReverseMap();
        CreateMap<OTSummaryReportOrgDP, OTSummaryReportOrgDTO>().ReverseMap();
        #endregion
        #endregion

        #region Payroll
        #region PayrollData
        CreateMap<PayrollRegisterDP, PayrollRegisterDTO>().ReverseMap();
        #endregion
        #region PayrollReport
        CreateMap<SalaryByDeptDP, SalaryByDeptDTO>().ReverseMap();
        CreateMap<SalaryByTeamDP, SalaryByTeamDTO>().ReverseMap();
        CreateMap<SalaryByCostctDP, SalaryByCostctDTO>().ReverseMap();
        CreateMap<SeveranceByDeptDP, SeveranceByDeptDTO>().ReverseMap();
        CreateMap<SeveranceByTeamDP, SeveranceByTeamDTO>().ReverseMap();
        CreateMap<SeveranceByCostctDP, SeveranceByCostctDTO>().ReverseMap();
        #endregion
        #endregion

        #region System Mngt
        #region Code Mngt
        CreateMap<CommonCode, CommonCodeDTO>().ReverseMap();
        CreateMap<CommonCodeDP, CommonCodeDTO>().ReverseMap();
        #endregion

        #region Security Mngt
        CreateMap<HRISLoginHistoryDP, HRISLoginHistoryDTO>().ReverseMap();
        CreateMap<HRISNonLoginHistoryDP, HRISNonLoginHistoryDTO>().ReverseMap();
        CreateMap<HRISNeverLoggedInDP, HRISNeverLoggedInDTO>().ReverseMap();
        #endregion
        #endregion
        #endregion
    }
}