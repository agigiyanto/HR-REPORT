using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using QuestPDF.Fluent;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface ITLPersonalSearchService
{
    Task<Document> TLPersonalSearchExportPdfAsync(DailyWorkTimeFileRequestDTO workTimeReqDTO);
}