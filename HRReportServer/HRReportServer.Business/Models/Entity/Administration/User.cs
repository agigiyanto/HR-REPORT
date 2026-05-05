using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRReportServer.Business.Models.Entity.Administration;

[Table("BS_USER")]
public class User : BaseEntity
{
    [Key]
    [Required]
    public int Person_ID { get; set; }

    [Required]
    public int Branch_ID { get; set; }

    [Required]
    [MaxLength(50)]
    public string User_ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string UserName { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(MAX)")]
    public string Password { get; set; }

    [Required]
    [MaxLength(6)]
    public string Emp_ID { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Eff_Status { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char ChgPassword { get; set; }

    [Required]
    [Column(TypeName = "char(1)")]
    public char Del_Flag { get; set; }
}