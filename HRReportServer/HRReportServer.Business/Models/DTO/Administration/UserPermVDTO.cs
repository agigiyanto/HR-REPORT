namespace HRReportServer.Business.Models.DTO.Administration;

public class UserPermVDTO
{
    public int Person_ID { get; set; }
    public int Branch_ID { get; set; }
    public string User_ID { get; set; }
    public string UserName { get; set; }
    public string Perm_Code { get; set; }
    public string Perm_Name { get; set; }
    public string? Description { get; set; }
    public char Eff_Status { get; set; }
    public char Del_Flag { get; set; }
}