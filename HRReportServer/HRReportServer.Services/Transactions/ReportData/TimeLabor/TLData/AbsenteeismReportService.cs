using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismReport.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class AbsenteeismReportService : IAbsenteeismReportService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public AbsenteeismReportService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<AbsenteeismReportDTO>> GetAbsenteeismReportByParamAsync(AbsenteeismRepRequestDTO absentRepDTO)
    {
        var absentRep = await _unitOfWorkDp.AbsenteeismReportRepository
            .GetAbsenteeismReportByParamAsync(absentRepDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismReportDTO>>(absentRep);
        return data;
    }

    public async Task<IEnumerable<AbsenteeismReportEmpDTO>> GetAbsenteeismReportEmpByParamAsync(AbsenteeismRepEmpRequestDTO absentRepEmpDTO)
    {
        var absentRepEmp = await _unitOfWorkDp.AbsenteeismReportRepository
            .GetAbsenteeismReportEmpByParamAsync(absentRepEmpDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismReportEmpDTO>>(absentRepEmp);
        return data;
    }

    public async Task<XLWorkbook> AbsenteeismReportExportExcelAsync(XLWorkbook workbook, AbsenteeismRepFileRequestDTO absentRepDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        var worksheet = workbook.Worksheets.Add("Absenteeism Report");
        var data = absentRepDTO.DocumentFiles;
        string hrStatus = absentRepDTO.HRStatus == "A" ? "Incumbent" : "Retirement";

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + absentRepDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + absentRepDTO.PunchDate2.ToString("yyyy-MM-dd") +
                                              $"{Environment.NewLine + hrStatus}";

        worksheet.Cell(currentRow, 1).Value = "Work Status";
        worksheet.Cell(currentRow, 2).Value = "Gender";
        worksheet.Cell(currentRow + 1, 2).Value = "Male";
        worksheet.Cell(currentRow + 1, 3).Value = "Female";
        worksheet.Cell(currentRow, 4).Value = "Total";
        worksheet.Cell(currentRow, 5).Value = "Shift";
        worksheet.Cell(currentRow + 1, 5).Value = "Pagi";
        worksheet.Cell(currentRow + 1, 6).Value = "Shift 1";
        worksheet.Cell(currentRow + 1, 7).Value = "Shift 2";
        worksheet.Cell(currentRow + 1, 8).Value = "Shift 3";
        worksheet.Cell(currentRow + 1, 9).Value = "Malam";
        worksheet.Cell(currentRow, 10).Value = "Total";

        worksheet.Column(1).Width = 20.29;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 2; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 8.29;
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";
            worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "B" || ccnm == "E")
            {
                int xplus = ccnm == "B" ? 1 : 4;
                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "2:" + ccnmr + "2").Merge();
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
            worksheet.Cell(dataRow, 1).Value = row.Work_Status_Nm;
            worksheet.Cell(dataRow, 2).Value = row.Male;
            worksheet.Cell(dataRow, 3).Value = row.Female;
            worksheet.Cell(dataRow, 4).Value = row.TotGender;
            worksheet.Cell(dataRow, 5).Value = row.Pagi;
            worksheet.Cell(dataRow, 6).Value = row.Shift1;
            worksheet.Cell(dataRow, 7).Value = row.Shift2;
            worksheet.Cell(dataRow, 8).Value = row.Shift3;
            worksheet.Cell(dataRow, 9).Value = row.Malam;
            worksheet.Cell(dataRow, 10).Value = row.TotShift;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> AbsenteeismReportEmpExportExcelAsync(XLWorkbook workbook, AbsenteeismRepEmpFileRequestDTO absentRepEmpDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };

        var worksheet = workbook.Worksheets.Add(absentRepEmpDTO.WorkStatus.Replace("/ ", ""));
        var data = absentRepEmpDTO.DocumentFiles;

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
        worksheet.Cell(currentRow, 11).Value = "Status";
        worksheet.Cell(currentRow, 12).Value = "Work Status";
        worksheet.Cell(currentRow, 13).Value = "Closed";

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
        worksheet.Column(12).Width = 20.29;
        worksheet.Column(13).Width = 10.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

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
            worksheet.Cell(dataRow, 11).Value = row.Work_Status;
            worksheet.Cell(dataRow, 12).Value = row.Work_Status_Nm;
            worksheet.Cell(dataRow, 13).Value = row.Closed_Flag;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }
}