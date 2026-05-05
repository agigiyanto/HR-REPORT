using HRReportServer.Business.Models.DTO.Administration;

namespace HRReportServer.Business.RequestHandlers;

public class UserNotification
{
    public UserNotification(bool isSuccess, int status, string message, UserTokenPermDTO data)
    {
        this.IsSuccess = isSuccess;
        this.Status = status;
        this.Message = message;
        this.Data = data;
    }

    public int Status { get; set; }
    public string Message { get; set; }
    public UserTokenPermDTO Data { get; set; }
    public bool IsSuccess { get; set; }
}