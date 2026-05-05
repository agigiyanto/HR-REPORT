using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus;
using HRReportServer.Business.Models.DTO.ReportData.SystemMngt.SecurityMngt.HRISLoginStatus.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.SystemMngt.SecurityMngt;

namespace HRReportServer.Services.Transactions.ReportData.SystemMngt.SecurityMngt;

public class HRISLoginStatusService : IHRISLoginStatusService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public HRISLoginStatusService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<HRISLoginHistoryDTO>> GetHRISLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        var logHistory = await _unitOfWorkDp.HRISLoginStatusRepository
            .GetHRISLoginHistoryByParamAsync(logHisReqDTO);

        var data = _mapper.Map<IEnumerable<HRISLoginHistoryDTO>>(logHistory);
        return data;
    }

    public async Task<IEnumerable<HRISNonLoginHistoryDTO>> GetHRISNonLoginHistoryByParamAsync(HRISLoginHistoryRequestDTO logHisReqDTO)
    {
        var everLogged = await _unitOfWorkDp.HRISLoginStatusRepository
            .GetHRISNonLoginHistoryByParamAsync(logHisReqDTO);

        var data = _mapper.Map<IEnumerable<HRISNonLoginHistoryDTO>>(everLogged);
        return data;
    }

    public async Task<IEnumerable<HRISNeverLoggedInDTO>> GetHRISNeverLoggedInByParamAsync(HRISNeverLoggedInRequestDTO neverLogReqDTO)
    {
        var neverLogged = await _unitOfWorkDp.HRISLoginStatusRepository
            .GetHRISNeverLoggedInByParamAsync(neverLogReqDTO);

        var data = _mapper.Map<IEnumerable<HRISNeverLoggedInDTO>>(neverLogged);
        return data;
    }

    public async Task<XLWorkbook> HRISLoginHistoryExportExcelAsync(XLWorkbook workbook, HRISLoginHistoryFileRequestDTO logHisReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I" };

        var worksheet = workbook.Worksheets.Add("HRIS Login History");
        var data = logHisReqDTO.DocumentFiles;

        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "Login Date";
        worksheet.Cell(currentRow, 2).Value = "User ID";
        worksheet.Cell(currentRow, 3).Value = "Emp No";
        worksheet.Cell(currentRow, 4).Value = "Emp Name";
        worksheet.Cell(currentRow, 5).Value = "Dept Name";
        worksheet.Cell(currentRow, 6).Value = "Org Code";
        worksheet.Cell(currentRow, 7).Value = "Org Name";
        worksheet.Cell(currentRow, 8).Value = "Gender";
        worksheet.Cell(currentRow, 9).Value = "Job Position";

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 10.29;
        worksheet.Column(3).Width = 8.29;
        worksheet.Column(4).Width = 26.29;
        worksheet.Column(5).Width = 28.29;
        worksheet.Column(6).Width = 15.29;
        worksheet.Column(7).Width = 30.29;
        worksheet.Column(8).Width = 10.29;
        worksheet.Column(9).Width = 20.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(3).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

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
            worksheet.Cell(dataRow, 1).Value = row.Action_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Action_Dt;
            worksheet.Cell(dataRow, 2).Value = row.UserID;
            worksheet.Cell(dataRow, 3).Value = row.EmpNo;
            worksheet.Cell(dataRow, 4).Value = row.Name;
            worksheet.Cell(dataRow, 5).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 6).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 7).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Gender;
            worksheet.Cell(dataRow, 9).Value = row.Job_Post_Nm;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> HRISNonLoginHistoryExportExcelAsync(XLWorkbook workbook, HRISNonLoginHistoryFileRequestDTO nonLogReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I" };

        var worksheet = workbook.Worksheets.Add("HRIS Ever Logged In");
        var data = nonLogReqDTO.DocumentFiles;

        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "Action Date";
        worksheet.Cell(currentRow, 2).Value = "User ID";
        worksheet.Cell(currentRow, 3).Value = "Emp No";
        worksheet.Cell(currentRow, 4).Value = "Emp Name";
        worksheet.Cell(currentRow, 5).Value = "Dept Name";
        worksheet.Cell(currentRow, 6).Value = "Org Code";
        worksheet.Cell(currentRow, 7).Value = "Org Name";
        worksheet.Cell(currentRow, 8).Value = "Gender";
        worksheet.Cell(currentRow, 9).Value = "Job Position";

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 10.29;
        worksheet.Column(3).Width = 8.29;
        worksheet.Column(4).Width = 26.29;
        worksheet.Column(5).Width = 28.29;
        worksheet.Column(6).Width = 15.29;
        worksheet.Column(7).Width = 30.29;
        worksheet.Column(8).Width = 10.29;
        worksheet.Column(9).Width = 20.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(3).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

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
            worksheet.Cell(dataRow, 1).Value = row.Action_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Action_Dt;
            worksheet.Cell(dataRow, 2).Value = row.UserID;
            worksheet.Cell(dataRow, 3).Value = row.EmpNo;
            worksheet.Cell(dataRow, 4).Value = row.Name;
            worksheet.Cell(dataRow, 5).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 6).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 7).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Gender;
            worksheet.Cell(dataRow, 9).Value = row.Job_Post_Nm;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> HRISNeverLoggedInExportExcelAsync(XLWorkbook workbook, HRISNeverLoggedInFileRequestDTO neverLogReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H" };

        var worksheet = workbook.Worksheets.Add("HRIS Never Logged In");
        var data = neverLogReqDTO.DocumentFiles;

        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "User ID";
        worksheet.Cell(currentRow, 2).Value = "Emp No";
        worksheet.Cell(currentRow, 3).Value = "Emp Name";
        worksheet.Cell(currentRow, 4).Value = "Dept Name";
        worksheet.Cell(currentRow, 5).Value = "Org Code";
        worksheet.Cell(currentRow, 6).Value = "Org Name";
        worksheet.Cell(currentRow, 7).Value = "Gender";
        worksheet.Cell(currentRow, 8).Value = "Job Position";

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 20.29;

        worksheet.Column(1).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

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
            worksheet.Cell(dataRow, 1).Value = row.UserID;
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Gender;
            worksheet.Cell(dataRow, 8).Value = row.Job_Post_Nm;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }
}