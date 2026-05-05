using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO;

public class BasicEntryDTO
{
    [Required]
    [MaxLength(50)]
    public string Created_By { get; set; }

    [MaxLength(50)]
    public string Updated_By { get; set; }
}