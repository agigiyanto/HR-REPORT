using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.Administration;

public class UserAccessLogEntryDTO
{
    [JsonIgnore]
    public int Person_ID { get; set; }
    public string Action_Url { get; set; }
}