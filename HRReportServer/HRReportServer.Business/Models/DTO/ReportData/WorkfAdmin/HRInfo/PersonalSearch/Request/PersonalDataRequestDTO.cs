using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;

public class PersonalDataRequestDTO
{
    [Required]
    [MaxLength(1)]
    [DefaultValue("A")]
    public string HRStatus { get; set; }

    [MaxLength(6)]
    public string EmpNo { get; set; }

    public int IsParticip { get; set; }
}