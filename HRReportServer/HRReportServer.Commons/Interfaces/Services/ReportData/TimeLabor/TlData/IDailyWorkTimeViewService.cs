using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;

namespace HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

public interface IDailyWorkTimeViewService
{
    Task<IEnumerable<DailyWorkTimeViewDTO>> GetDailyWorkTimeViewByParamAsync(DailyWorkTimeViewRequestDTO workTimeReqDTO);
    Task<XLWorkbook> DailyWorkTimeViewExportExcelAsync(XLWorkbook workbook, DailyWorkTimeFileRequestDTO workTimeReqDTO);
}