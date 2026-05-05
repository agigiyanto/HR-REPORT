using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.Administration;

public class UserPermV
{
    public int Person_ID { get; set; }

    public int Branch_ID { get; set; }

    [MaxLength(50)]
    public string User_ID { get; set; }

    [MaxLength(100)]
    public string UserName { get; set; }

    [MaxLength(50)]
    public string Perm_Code { get; set; }

    [MaxLength(100)]
    public string Perm_Name { get; set; }

    [MaxLength(150)]
    public string? Description { get; set; }

    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}