using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.BasicSetting;

public class CommonCodeDP : DetailEntity
{
    public int Common_ID { get; set; }

    public int Line_ID { get; set; }

    [MaxLength(20)]
    public string Code { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    public char Eff_Status { get; set; }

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

    public int Sort { get; set; }

    [MaxLength(255)]
    public string? Remark { get; set; }
}