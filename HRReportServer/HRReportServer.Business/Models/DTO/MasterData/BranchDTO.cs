using System.Text.Json.Serialization;
using HRReportServer.Business.Models.Entity;

namespace HRReportServer.Business.Models.DTO.MasterData;

public class BranchDTO : BaseEntity
{
    [JsonIgnore]
    public int Branch_ID { get; set; }
    public string Comp_Code { get; set; }
    public string Branch_Code { get; set; }
    public string Branch_Name { get; set; }
    public string FullName { get; set; }
    public string? District { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
}