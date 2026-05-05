using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalDataPhtDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    public byte[] Photo { get; set; }
}