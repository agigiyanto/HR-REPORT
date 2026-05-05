using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.AbsenteeismSummary.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class AbsenteeismSummaryService : IAbsenteeismSummaryService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public AbsenteeismSummaryService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<AbsenteeismSummaryAcmDTO>> GetAbsenteeismSummaryAcmByParamAsync(AbsenteeismSumRequestDTO absentSumDTO)
    {
        var absentSum = await _unitOfWorkDp.AbsenteeismSummaryRepository
            .GetAbsenteeismSummaryAcmByParamAsync(absentSumDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismSummaryAcmDTO>>(absentSum);
        return data;
    }

    public async Task<IEnumerable<AbsenteeismSummaryAcmDtDTO>> GetAbsenteeismSummaryAcmDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        var absentSumDt = await _unitOfWorkDp.AbsenteeismSummaryRepository
            .GetAbsenteeismSummaryAcmDtByParamAsync(absentSumDtDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismSummaryAcmDtDTO>>(absentSumDt);
        return data;
    }

    public async Task<IEnumerable<AbsenteeismSummaryConDTO>> GetAbsenteeismSummaryConByParamAsync(AbsenteeismSumRequestDTO absentSumDTO)
    {
        var absentSum = await _unitOfWorkDp.AbsenteeismSummaryRepository
            .GetAbsenteeismSummaryConByParamAsync(absentSumDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismSummaryConDTO>>(absentSum);
        return data;
    }

    public async Task<IEnumerable<AbsenteeismSummaryConDtDTO>> GetAbsenteeismSummaryConDtByParamAsync(AbsenteeismSumDtRequestDTO absentSumDtDTO)
    {
        var absentSumDt = await _unitOfWorkDp.AbsenteeismSummaryRepository
            .GetAbsenteeismSummaryConDtByParamAsync(absentSumDtDTO);

        var data = _mapper.Map<IEnumerable<AbsenteeismSummaryConDtDTO>>(absentSumDt);
        return data;
    }

    public async Task<XLWorkbook> AbsenteeismSummaryAcmExportExcelAsync(XLWorkbook workbook, AbsenteeismSumAcmFileRequestDTO absentSumAcmDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        var worksheet = workbook.Worksheets.Add("Absent Summary Accumulation");
        var data = absentSumAcmDTO.DocumentFiles;
        string hrStatus = absentSumAcmDTO.HRStatus == "A" ? "Incumbent" : "Retirement";

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + absentSumAcmDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + absentSumAcmDTO.PunchDate2.ToString("yyyy-MM-dd") +
                                              $"{Environment.NewLine + absentSumAcmDTO.Absent + " ~ " + hrStatus}";

        worksheet.Cell(currentRow, 1).Value = "Emp No";
        worksheet.Cell(currentRow, 2).Value = "Emp Name";
        worksheet.Cell(currentRow, 3).Value = "Dept Name";
        worksheet.Cell(currentRow, 4).Value = "Org Code";
        worksheet.Cell(currentRow, 5).Value = "Org Name";
        worksheet.Cell(currentRow, 6).Value = "Gender";
        worksheet.Cell(currentRow, 7).Value = "Job Position";
        worksheet.Cell(currentRow, 8).Value = "Count";
        worksheet.Cell(currentRow, 9).Value = "First Date";
        worksheet.Cell(currentRow, 10).Value = "Last Date";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 26.29;
        worksheet.Column(3).Width = 28.29;
        worksheet.Column(4).Width = 15.29;
        worksheet.Column(5).Width = 30.29;
        worksheet.Column(6).Width = 10.29;
        worksheet.Column(7).Width = 20.29;
        worksheet.Column(8).Width = 7;
        worksheet.Column(9).Width = 10.29;
        worksheet.Column(10).Width = 10.29;

        worksheet.Column(1).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(9).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(10).Style.DateFormat.Format = "yyyy-MM-dd";

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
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
            worksheet.Cell(dataRow, 1).Value = row.EmpNo;
            worksheet.Cell(dataRow, 2).Value = row.Name;
            worksheet.Cell(dataRow, 3).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 4).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 5).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 6).Value = row.Gender;
            worksheet.Cell(dataRow, 7).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Cnt;
            worksheet.Cell(dataRow, 9).Value = row.First_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.First_Dt;
            worksheet.Cell(dataRow, 10).Value = row.Last_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Last_Dt;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> AbsenteeismSummaryAcmDtExportExcelAsync(XLWorkbook workbook, AbsenteeismSumAcmDtFileRequestDTO absentSumAcmDtDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };

        var worksheet = workbook.Worksheets.Add(absentSumAcmDtDTO.EmpNo);
        var data = absentSumAcmDtDTO.DocumentFiles;

        return workbook;
    }

    public async Task<XLWorkbook> AbsenteeismSummaryConExportExcelAsync(XLWorkbook workbook, AbsenteeismSumConFileRequestDTO absentSumConDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        var worksheet = workbook.Worksheets.Add("Absent Summary Continue");
        var data = absentSumConDTO.DocumentFiles;
        string hrStatus = absentSumConDTO.HRStatus == "A" ? "Incumbent" : "Retirement";

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + absentSumConDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + absentSumConDTO.PunchDate2.ToString("yyyy-MM-dd") +
                                              $"{Environment.NewLine + absentSumConDTO.Absent + " ~ " + hrStatus}";

        worksheet.Cell(currentRow, 1).Value = "Emp No";
        worksheet.Cell(currentRow, 2).Value = "Emp Name";
        worksheet.Cell(currentRow, 3).Value = "Dept Name";
        worksheet.Cell(currentRow, 4).Value = "Org Code";
        worksheet.Cell(currentRow, 5).Value = "Org Name";
        worksheet.Cell(currentRow, 6).Value = "Gender";
        worksheet.Cell(currentRow, 7).Value = "Job Position";
        worksheet.Cell(currentRow, 8).Value = "Count";
        worksheet.Cell(currentRow, 9).Value = "Start Date";
        worksheet.Cell(currentRow, 10).Value = "End Date";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 26.29;
        worksheet.Column(3).Width = 28.29;
        worksheet.Column(4).Width = 15.29;
        worksheet.Column(5).Width = 30.29;
        worksheet.Column(6).Width = 10.29;
        worksheet.Column(7).Width = 20.29;
        worksheet.Column(8).Width = 7;
        worksheet.Column(9).Width = 10.29;
        worksheet.Column(10).Width = 10.29;

        worksheet.Column(1).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(9).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(10).Style.DateFormat.Format = "yyyy-MM-dd";

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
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
            worksheet.Cell(dataRow, 1).Value = row.EmpNo;
            worksheet.Cell(dataRow, 2).Value = row.Name;
            worksheet.Cell(dataRow, 3).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 4).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 5).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 6).Value = row.Gender;
            worksheet.Cell(dataRow, 7).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Cnt;
            worksheet.Cell(dataRow, 9).Value = row.Start_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Start_Dt;
            worksheet.Cell(dataRow, 10).Value = row.End_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.End_Dt;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> AbsenteeismSummaryConDtExportExcelAsync(XLWorkbook workbook, AbsenteeismSumConDtFileRequestDTO absentSumConDtDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };

        var worksheet = workbook.Worksheets.Add(absentSumConDtDTO.EmpNo);
        var data = absentSumConDtDTO.DocumentFiles;

        return workbook;
    }
}