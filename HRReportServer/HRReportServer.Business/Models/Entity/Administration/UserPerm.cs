using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.Administration;

[Table("BS_USER_PERM")]
public class UserPerm
{
    [Key]
    [Required]
    public int Person_ID { get; set; }

    [Key]
    [Required]
    public int Perm_ID { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}