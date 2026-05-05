namespace HRReportServer.Business.RequestHandlers;

public class ResponseNotification
{
    public ResponseNotification(bool isSuccess, int status, string message, object? data)
    {
        this.IsSuccess = isSuccess;
        this.Status = status;
        this.Message = message;
        this.Data = data;
    }

    public int Status { get; set; }
    public string Message { get; set; }
    public object? Data { get; set; }
    public bool IsSuccess { get; set; }
}