using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.DailyWorkTimeView.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class DailyWorkTimeViewService : IDailyWorkTimeViewService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public DailyWorkTimeViewService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<DailyWorkTimeViewDTO>> GetDailyWorkTimeViewByParamAsync(DailyWorkTimeViewRequestDTO workTimeReqDTO)
    {
        var dailyWorkTime = await _unitOfWorkDp.DailyWorkTimeViewRepository
            .GetDailyWorkTimeViewByParamAsync(workTimeReqDTO);

        var data = _mapper.Map<IEnumerable<DailyWorkTimeViewDTO>>(dailyWorkTime);
        return data;
    }

    public async Task<XLWorkbook> DailyWorkTimeViewExportExcelAsync(XLWorkbook workbook, DailyWorkTimeFileRequestDTO workTimeReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH" };

        var worksheet = workbook.Worksheets.Add("Daily Work Time View");
        var data = workTimeReqDTO.DocumentFiles;

        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "Date";
        worksheet.Cell(currentRow, 2).Value = "Emp No";
        worksheet.Cell(currentRow, 3).Value = "Emp Name";
        worksheet.Cell(currentRow, 4).Value = "Dept Name";
        worksheet.Cell(currentRow, 5).Value = "Org Code";
        worksheet.Cell(currentRow, 6).Value = "Org Name";
        worksheet.Cell(currentRow, 7).Value = "Gender";
        worksheet.Cell(currentRow, 8).Value = "Job Position";
        worksheet.Cell(currentRow, 9).Value = "Shift Name";
        worksheet.Cell(currentRow, 10).Value = "Shift Code";
        worksheet.Cell(currentRow, 11).Value = "Type";
        worksheet.Cell(currentRow, 12).Value = "Status";
        worksheet.Cell(currentRow, 13).Value = "Work Status";
        worksheet.Cell(currentRow, 14).Value = "Closed";
        worksheet.Cell(currentRow, 15).Value = "IN";
        worksheet.Cell(currentRow + 1, 15).Value = "Schedule";
        worksheet.Cell(currentRow + 1, 16).Value = "Time";
        worksheet.Cell(currentRow + 1, 17).Value = "Code";
        worksheet.Cell(currentRow, 18).Value = "OUT";
        worksheet.Cell(currentRow + 1, 18).Value = "Schedule";
        worksheet.Cell(currentRow + 1, 19).Value = "Time";
        worksheet.Cell(currentRow + 1, 20).Value = "Code";
        worksheet.Cell(currentRow, 21).Value = "Weekday";
        worksheet.Cell(currentRow + 1, 21).Value = "Base";
        worksheet.Cell(currentRow + 1, 22).Value = "OT";
        worksheet.Cell(currentRow, 23).Value = "Expect OT";
        worksheet.Cell(currentRow, 24).Value = "NOR OT";
        worksheet.Cell(currentRow + 1, 24).Value = "150%";
        worksheet.Cell(currentRow + 1, 25).Value = "200%";
        worksheet.Cell(currentRow, 26).Value = "HOL OT";
        worksheet.Cell(currentRow + 1, 26).Value = "200%";
        worksheet.Cell(currentRow + 1, 27).Value = "300%";
        worksheet.Cell(currentRow + 1, 28).Value = "400%";
        worksheet.Cell(currentRow, 29).Value = "Late Time";
        worksheet.Cell(currentRow, 30).Value = "Early Time";
        worksheet.Cell(currentRow, 31).Value = "P/S";
        worksheet.Cell(currentRow, 32).Value = "Leave";
        worksheet.Cell(currentRow, 33).Value = "Absent Reason";
        worksheet.Cell(currentRow, 34).Value = "SC";

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 20.29;
        worksheet.Column(9).Width = 36.29;
        worksheet.Column(10).Width = 15.29;
        worksheet.Column(11).Width = 10.29;
        worksheet.Column(12).Width = 10.29;
        worksheet.Column(13).Width = 20.29;
        worksheet.Column(14).Width = 10.29;
        worksheet.Column(15).Width = 10.29;
        worksheet.Column(16).Width = 10.29;
        worksheet.Column(17).Width = 8.29;
        worksheet.Column(18).Width = 10.29;
        worksheet.Column(19).Width = 10.29;
        worksheet.Column(20).Width = 8.29;
        worksheet.Column(21).Width = 10.29;
        worksheet.Column(22).Width = 10.29;
        worksheet.Column(23).Width = 10.29;
        worksheet.Column(24).Width = 10.29;
        worksheet.Column(25).Width = 10.29;
        worksheet.Column(26).Width = 10.29;
        worksheet.Column(27).Width = 10.29;
        worksheet.Column(28).Width = 10.29;
        worksheet.Column(29).Width = 10.29;
        worksheet.Column(30).Width = 10.29;
        worksheet.Column(31).Width = 10.29;
        worksheet.Column(32).Width = 22.29;
        worksheet.Column(33).Width = 28.29;
        worksheet.Column(34).Width = 8.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 14; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "O" || ccnm == "R" || ccnm == "U" ||
                ccnm == "X" || ccnm == "Z")
            {
                int xplus = ccnm == "U" || ccnm == "X" ? 1 : 2;
                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "1:" + ccnmr + "1").Merge();
            }

            for (int z = 0; z < 2; z++)
            {
                worksheet.Row(currentRow + z).Height = 15;
                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
                worksheet.Cell(currentRow + z, x + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(currentRow + z, x + 1).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(currentRow + z, x + 1).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
                worksheet.Cell(currentRow + z, x + 1).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        var dataRow = currentRow + 2;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow, 1).Value = row.Tl_Date.ToString() == "0001/01/01 00:00:00" ? "" : row.Tl_Date;
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Gender;
            worksheet.Cell(dataRow, 8).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 9).Value = row.Shift_Name;
            worksheet.Cell(dataRow, 10).Value = row.Shift_Cd;
            worksheet.Cell(dataRow, 11).Value = row.Shift_Type;
            worksheet.Cell(dataRow, 12).Value = row.Work_Status;
            worksheet.Cell(dataRow, 13).Value = row.Work_Status_Nm;
            worksheet.Cell(dataRow, 14).Value = row.Closed_Flag;
            worksheet.Cell(dataRow, 15).Value = row.Sched_Begin_Time;
            worksheet.Cell(dataRow, 16).Value = row.Begin_Time;
            worksheet.Cell(dataRow, 17).Value = row.Begin_Status;
            worksheet.Cell(dataRow, 18).Value = row.Sched_End_Time;
            worksheet.Cell(dataRow, 19).Value = row.End_Time;
            worksheet.Cell(dataRow, 20).Value = row.End_Status;
            worksheet.Cell(dataRow, 21).Value = row.Week_Base; //== 0 ? "" : row.Week_Base;
            worksheet.Cell(dataRow, 22).Value = row.Week_OT; //== 0 ? "" : row.Week_OT;
            worksheet.Cell(dataRow, 23).Value = row.Exp_OT; //== 0 ? "" : row.Exp_OT;
            worksheet.Cell(dataRow, 24).Value = row.Nor_OT_15; //== 0 ? "" : row.Nor_OT_15;
            worksheet.Cell(dataRow, 25).Value = row.Nor_OT_20; //== 0 ? "" : row.Nor_OT_20;
            worksheet.Cell(dataRow, 26).Value = row.Hol_OT_20; //== 0 ? "" : row.Hol_OT_20;
            worksheet.Cell(dataRow, 27).Value = row.Hol_OT_30; //== 0 ? "" : row.Hol_OT_30;
            worksheet.Cell(dataRow, 28).Value = row.Hol_OT_40; //== 0 ? "" : row.Hol_OT_40;
            worksheet.Cell(dataRow, 29).Value = row.Late_Time;
            worksheet.Cell(dataRow, 30).Value = row.Early_Time;
            worksheet.Cell(dataRow, 31).Value = row.Ps;
            worksheet.Cell(dataRow, 32).Value = row.Abs_Take_Nm;
            worksheet.Cell(dataRow, 33).Value = row.Absent_Reason;
            worksheet.Cell(dataRow, 34).Value = row.IsSC ? "Y" : "";

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }
}