using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.Administration;

[Table("BS_PERMISSION_01")]
public class UserMenu
{
    [Key]
    [Required]
    public int Person_ID { get; set; }

    [Key]
    [Required]
    public int Menu_ID { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}