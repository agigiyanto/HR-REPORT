using System.Text.Json;

namespace HRReportServer.Business.RequestHandlers;

public class ErrorNotification
{
    public int Status { get; set; }
    public string Message { get; set; }

    public override string ToString()
    {
        return JsonSerializer.Serialize(this);
    }
}