using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.Administration;

namespace HRReportServer.Commons.Interfaces.Services.Administration;

public interface IUserService
{
    Task<UserTokenPermDTO> SigninAsync(AuthenticateRequestDTO requestDTO);
    Task<ValidationDTO> SaveUserAccessLogAsync(UserAccessLogEntryDTO userAccLog);
}