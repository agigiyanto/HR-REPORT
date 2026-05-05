namespace HRReportServer.Business.Models.Entity;

public class BaseEntity
{
    public DateTime Created_Date { get; set; }
    public string Created_By { get; set; }
    public DateTime? Updated_Date { get; set; }
    public string? Updated_By { get; set; }
}