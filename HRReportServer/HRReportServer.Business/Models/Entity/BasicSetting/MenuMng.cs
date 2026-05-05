using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.BasicSetting;

[Table("BS_MENUMNG")]

public class MenuMng : BaseEntity
{
    [Key]
    [Required]
    public int Menu_ID { get; set; }

    [Required]
    public int Parent_Menu_ID { get; set; }

    [Required]
    [MaxLength(3)]
    public string Menu_Type { get; set; }

    [Required]
    [MaxLength(50)]
    public string Menu_Name { get; set; }

    [MaxLength(100)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Relate_Image_Path { get; set; }

    [MaxLength(50)]
    public string? Relate_Image_Name { get; set; }

    [Column(TypeName = "nvarchar(MAX)")]
    public string? Program_Url { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }

    [Required]
    public int Sort { get; set; }
}