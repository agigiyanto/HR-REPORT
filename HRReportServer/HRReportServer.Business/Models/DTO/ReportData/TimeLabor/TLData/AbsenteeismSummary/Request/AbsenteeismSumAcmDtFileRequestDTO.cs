using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;

public class AbsenteeismSumAcmDtFileRequestDTO
{
    [MaxLength(6)]
    public string EmpNo { get; set; }

    public IEnumerable<AbsenteeismSummaryAcmDtDTO>? DocumentFiles { get; set; }
}