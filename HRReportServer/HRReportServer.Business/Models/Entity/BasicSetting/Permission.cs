using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.BasicSetting;

[Table("BS_PERMISSION")]
public class Permission : BaseEntity
{
    [Key]
    [Required]
    public int Perm_ID { get; set; }

    [Required]
    public int Branch_ID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Perm_Code { get; set; }

    [Required]
    [MaxLength(100)]
    public string Perm_Name { get; set; }

    [MaxLength(150)]
    public string? Description { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}