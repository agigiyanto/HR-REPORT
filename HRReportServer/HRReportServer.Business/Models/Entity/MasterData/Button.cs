using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.MasterData;

[Table("MD_BUTTON")]
public class Button : BaseEntity
{
    [Key]
    [Required]
    public int Button_ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Button_Code { get; set; }

    [Required]
    [MaxLength(100)]
    public string Button_Name { get; set; }

    [MaxLength(150)]
    public string? Action_Url { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
    
    [Required]
    public int Sort { get; set; }
}