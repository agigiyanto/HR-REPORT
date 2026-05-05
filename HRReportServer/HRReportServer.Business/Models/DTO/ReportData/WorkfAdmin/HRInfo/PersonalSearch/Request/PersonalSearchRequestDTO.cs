using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;

public class PersonalSearchRequestDTO : BasicPersonRequestDTO
{
    [Required]
    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }

    [MaxLength(10)]
    [DefaultValue("")]
    public string HireDate1 { get; set; }

    [MaxLength(10)]
    [DefaultValue("")]
    public string HireDate2 { get; set; }

    [MaxLength(10)]
    [DefaultValue("")]
    public string RetireDate1 { get; set; }

    [MaxLength(10)]
    [DefaultValue("")]
    public string RetireDate2 { get; set; }

    [MaxLength(6)]
    public string EmpNo { get; set; }

    /*public bool UnionMore { get; set; }*/
    public bool ProdWorker { get; set; }
}