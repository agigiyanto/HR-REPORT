using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalDataPhtDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public byte[] Photo { get; set; }
}