using System.Xml.Linq;
using AutoMapper;
using HRReportServer.Business.AppSettings;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.Administration;
using HRReportServer.Commons.Helpers;
using HRReportServer.Commons.Interfaces.Repositories.Unity;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.Administration;
using HRReportServer.Services.Services.Interface;

namespace HRReportServer.Services.Transactions.Administration;

public class UserService : IUserService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUnitOfWorkDp _unitOfWorkDp;
    private readonly IJWTManager _jwtManager;
    private readonly AppConfig _appConfig;

    public UserService(
        IMapper mapper,
        IUnitOfWork unitOfWork,
        IUnitOfWorkDp unitOfWorkDp,
        IJWTManager jwtManager,
        AppConfig appConfig)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _unitOfWorkDp = unitOfWorkDp;
        _jwtManager = jwtManager;
        _appConfig = appConfig;
    }

    public async Task<UserTokenPermDTO> SigninAsync(AuthenticateRequestDTO requestDTO)
    {
        var passwordEncrypt = PasswordHelper.PasswordEncryption(requestDTO.Password, _appConfig.HelperPassKey);
        var regUser = await _unitOfWork.UserRepository
            .GetSingleByParamAsync(a => a.Eff_Status == 'A' &&
                                        a.User_ID.ToLower() == requestDTO.User_ID.ToLower() &&
                                        a.Password == passwordEncrypt);

        if (regUser == null) return null;
        var user = await _unitOfWork.UserRepository.GetSingleByParamAsync(a => a.User_ID == regUser.User_ID && a.Eff_Status == 'A' && a.Del_Flag == 'N');
        var branch = await _unitOfWork.BranchRepository.GetSingleByParamAsync(a => a.Branch_ID == user.Branch_ID);

        var userMap = _mapper.Map<AuthenticateUserDTO>(user);
        userMap.Person_ID = user.Person_ID;
        userMap.User_ID = user.User_ID;
        userMap.UserName = user.UserName;
        userMap.Branch_ID = user.Branch_ID;
        userMap.Branch_Code = branch.Branch_Code;
        userMap.Branch_Name = branch.Branch_Name;
        userMap.ChgPassword = user.ChgPassword;

        var tokenInstance = _jwtManager.GenerateJwtToken(userMap);
        var data = new UserTokenPermDTO
        {
            AccessToken = tokenInstance.AccessToken,
            RefreshToken = tokenInstance.RefreshToken,
            User = new AuthenticateUserDTO {
                Person_ID = user.Person_ID,
                User_ID = user.User_ID,
                UserName = user.UserName,
                Branch_ID = user.Branch_ID,
                Branch_Code = branch.Branch_Code,
                Branch_Name = branch.Branch_Name,
                ChgPassword = user.ChgPassword,
            },
            Expiration = tokenInstance.Expiration,
        };

        return data;
    }

    public async Task<ValidationDTO> SaveUserAccessLogAsync(UserAccessLogEntryDTO userAccLog)
    {
        var validationResult = new ValidationDTO();

        try
        {
            XElement xmlElements = new XElement("UserAccessEntry",
                                   new XElement("UserAccessLog",
                                       new XElement("Person_ID", userAccLog.Person_ID),
                                       new XElement("Action_Url", userAccLog.Action_Url)
                                   ));

            var result = await _unitOfWorkDp.UserRepository
                .SaveUserAccessLogAsync(xmlElements);

            if (result != null)
            {
                validationResult.Code = result.Code;
                validationResult.Status = result.Status;
                validationResult.Message = result.Message;
                validationResult.Result = result.Result;
                validationResult.ValidID = result.ValidID;
            }
        }
        catch (Exception ex)
        {
            validationResult.Code = 500;
            validationResult.Status = "error";
            validationResult.Message = ex.Message;
            validationResult.Result = "";
            validationResult.ValidID = 0;
        }

        return validationResult;
    }
}