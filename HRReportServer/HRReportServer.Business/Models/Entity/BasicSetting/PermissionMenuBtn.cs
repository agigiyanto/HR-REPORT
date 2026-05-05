using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.BasicSetting;

[Table("BS_PERMISSION_02")]
public class PermissionMenuBtn
{
    [Key]
    [Required]
    public int Perm_ID { get; set; }

    [Key]
    [Required]
    public int Menu_ID { get; set; }

    [Key]
    [Required]
    public int Button_ID { get; set; }

    [MaxLength(150)]
    public string? Action_Url { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}