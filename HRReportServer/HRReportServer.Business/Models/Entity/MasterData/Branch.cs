using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.MasterData;

[Table("MD_BRANCH")]
public class Branch : BaseEntity
{
    [Key]
    [Required]
    public int Branch_ID { get; set; }

    [Required]
    [MaxLength(20)]
    public string Comp_Code { get; set; }

    [Required]
    [MaxLength(3)]
    public string Branch_Code { get; set; }

    [Required]
    [MaxLength(100)]
    public string Branch_Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; }

    [MaxLength(100)]
    public string? District { get; set; }

    [MaxLength(3)]
    public string? State { get; set; }

    [MaxLength(3)]
    public string? Country { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }
    
    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}