using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.BasicSetting;

[Table("BS_COMMON_CODE_01")]
public class CommonCode : DetailEntity
{
    [Key]
    [Required]
    public int Common_ID { get; set; }

    [Key]
    [Required]
    public int Line_ID { get; set; }

    [Required]
    [MaxLength(20)]
    public string Code { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }

    [MaxLength(50)]
    public string? Rel_Code { get; set; }

    [MaxLength(100)]
    public string? Attr01 { get; set; }

    [MaxLength(100)]
    public string? Attr02 { get; set; }

    [MaxLength(100)]
    public string? Attr03 { get; set; }

    [MaxLength(100)]
    public string? Attr04 { get; set; }

    [MaxLength(100)]
    public string? Attr05 { get; set; }

    [Required]
    public int Sort { get; set; }

    [MaxLength(255)]
    public string? Remark { get; set; }
}