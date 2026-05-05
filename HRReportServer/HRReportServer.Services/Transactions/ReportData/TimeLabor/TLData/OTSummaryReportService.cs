using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.OTSummaryReport.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class OTSummaryReportService : IOTSummaryReportService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public OTSummaryReportService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<OTSummaryReportEmpDTO>> GetOTSummaryReportEmpByParamAsync(OTSummaryReportEmpRequestDTO otSumEmpDTO)
    {
        var otSumEmp = await _unitOfWorkDp.OTSummaryReportRepository
            .GetOTSummaryReportEmpByParamAsync(otSumEmpDTO);

        var data = _mapper.Map<IEnumerable<OTSummaryReportEmpDTO>>(otSumEmp);
        return data;
    }

    public async Task<IEnumerable<OTSummaryReportDeptDTO>> GetOTSummaryReportDeptByParamAsync(OTSummaryReportRequestDTO otSumRepDTO)
    {
        var otSumDept = await _unitOfWorkDp.OTSummaryReportRepository
            .GetOTSummaryReportDeptByParamAsync(otSumRepDTO);

        var data = _mapper.Map<IEnumerable<OTSummaryReportDeptDTO>>(otSumDept);
        return data;
    }

    public async Task<IEnumerable<OTSummaryReportOrgDTO>> GetOTSummaryReportOrgByParamAsync(OTSummaryReportRequestDTO otSumRepDTO)
    {
        var otSumOrg = await _unitOfWorkDp.OTSummaryReportRepository
            .GetOTSummaryReportOrgByParamAsync(otSumRepDTO);

        var data = _mapper.Map<IEnumerable<OTSummaryReportOrgDTO>>(otSumOrg);
        return data;
    }

    public async Task<XLWorkbook> OTSummaryReportEmpExportExcelAsync(XLWorkbook workbook, OTSummaryReportEmpFileRequestDTO otSumEmpDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W", "X", "Y", "Z", "AA", "AB" };

        var worksheet = workbook.Worksheets.Add("OT - Summary Report By Emp");
        var data = otSumEmpDTO.DocumentFiles;
        var hrStatus = data.Max(obj => obj.Hr_Status_Nm);
        //var payym = Convert.ToDateTime(data.Max(obj => obj.Payym));

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + otSumEmpDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + otSumEmpDTO.PunchDate2.ToString("yyyy-MM-dd") +
                                              $"{Environment.NewLine + hrStatus}";

        worksheet.Cell(currentRow, 1).Value = "Period";
        worksheet.Cell(currentRow, 2).Value = "Emp No";
        worksheet.Cell(currentRow, 3).Value = "Emp Name";
        worksheet.Cell(currentRow, 4).Value = "Dept Name";
        worksheet.Cell(currentRow, 5).Value = "Org Code";
        worksheet.Cell(currentRow, 6).Value = "Org Name";
        worksheet.Cell(currentRow, 7).Value = "HR Status";
        worksheet.Cell(currentRow, 8).Value = "Basic OT";
        worksheet.Cell(currentRow, 9).Value = "Expect Overtime";
        worksheet.Cell(currentRow + 1, 9).Value = "150%";
        worksheet.Cell(currentRow + 1, 10).Value = "Amount";
        worksheet.Cell(currentRow + 1, 11).Value = "200%";
        worksheet.Cell(currentRow + 1, 12).Value = "Amount";
        worksheet.Cell(currentRow + 1, 13).Value = "300%";
        worksheet.Cell(currentRow + 1, 14).Value = "Amount";
        worksheet.Cell(currentRow + 1, 15).Value = "400%";
        worksheet.Cell(currentRow + 1, 16).Value = "Amount";
        worksheet.Cell(currentRow, 17).Value = "Total OT";
        worksheet.Cell(currentRow, 18).Value = "Total Amount";
        worksheet.Cell(currentRow, 19).Value = "Schedule Overtime";
        worksheet.Cell(currentRow + 1, 19).Value = "150%";
        worksheet.Cell(currentRow + 1, 20).Value = "Amount";
        worksheet.Cell(currentRow + 1, 21).Value = "200%";
        worksheet.Cell(currentRow + 1, 22).Value = "Amount";
        worksheet.Cell(currentRow + 1, 23).Value = "300%";
        worksheet.Cell(currentRow + 1, 24).Value = "Amount";
        worksheet.Cell(currentRow + 1, 25).Value = "400%";
        worksheet.Cell(currentRow + 1, 26).Value = "Amount";
        worksheet.Cell(currentRow, 27).Value = "Total OT";
        worksheet.Cell(currentRow, 28).Value = "Total Amount";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM";
        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 8; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 11.29;
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0.0#_);(#,##0);\"-\"";
            worksheet.Column(icol).Style.Alignment.Horizontal = icol % 2 == 0 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Center;
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "I" || ccnm == "S")
            {
                int xplus = 7;
                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "2:" + ccnmr + "2").Merge();
            }

            for (int z = 0; z < 2; z++)
            {
                worksheet.Row(currentRow + z).Height = 15;
                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.WrapText = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        var dataRow = currentRow + 2;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow, 1).Value = row.Payym;
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Hr_Status_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Basic_OT;
            worksheet.Cell(dataRow, 9).Value = row.Exp_OT150_Hrs;
            worksheet.Cell(dataRow, 10).Value = row.Exp_OT150_Amt;
            worksheet.Cell(dataRow, 11).Value = row.Exp_OT200_Hrs;
            worksheet.Cell(dataRow, 12).Value = row.Exp_OT200_Amt;
            worksheet.Cell(dataRow, 13).Value = row.Exp_OT300_Hrs;
            worksheet.Cell(dataRow, 14).Value = row.Exp_OT300_Amt;
            worksheet.Cell(dataRow, 15).Value = row.Exp_OT400_Hrs;
            worksheet.Cell(dataRow, 16).Value = row.Exp_OT400_Amt;
            worksheet.Cell(dataRow, 17).Value = row.Exp_OTTot_Hrs;
            worksheet.Cell(dataRow, 18).Value = row.Exp_OTTot_Amt;
            worksheet.Cell(dataRow, 19).Value = row.Act_OT150_Hrs;
            worksheet.Cell(dataRow, 20).Value = row.Act_OT150_Amt;
            worksheet.Cell(dataRow, 21).Value = row.Act_OT200_Hrs;
            worksheet.Cell(dataRow, 22).Value = row.Act_OT200_Amt;
            worksheet.Cell(dataRow, 23).Value = row.Act_OT300_Hrs;
            worksheet.Cell(dataRow, 24).Value = row.Act_OT300_Amt;
            worksheet.Cell(dataRow, 25).Value = row.Act_OT400_Hrs;
            worksheet.Cell(dataRow, 26).Value = row.Act_OT400_Amt;
            worksheet.Cell(dataRow, 27).Value = row.Act_OTTot_Hrs;
            worksheet.Cell(dataRow, 28).Value = row.Act_OTTot_Amt;

            if (row.EmpNo != "Total")
            {
                if (row.Diff_OT_150_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 9).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 19).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 9).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 19).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_200_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 11).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 21).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 11).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 21).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_300_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 13).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 23).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 13).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 23).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_400_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 15).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 25).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 15).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 25).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }
            }

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }

    public async Task<XLWorkbook> OTSummaryReportDeptExportExcelAsync(XLWorkbook workbook, OTSummaryReportDeptFileRequestDTO otSumDeptDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W" };

        var worksheet = workbook.Worksheets.Add("OT - Summary Report By Dept");
        var data = otSumDeptDTO.DocumentFiles;
        //var payym = Convert.ToDateTime(data.Max(obj => obj.Payym));

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + otSumDeptDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + otSumDeptDTO.PunchDate2.ToString("yyyy-MM-dd");

        worksheet.Cell(currentRow, 1).Value = "Period";
        worksheet.Cell(currentRow, 2).Value = "Dept Name";
        worksheet.Cell(currentRow, 3).Value = "Basic OT";
        worksheet.Cell(currentRow, 4).Value = "Expect Overtime";
        worksheet.Cell(currentRow + 1, 4).Value = "150%";
        worksheet.Cell(currentRow + 1, 5).Value = "Amount";
        worksheet.Cell(currentRow + 1, 6).Value = "200%";
        worksheet.Cell(currentRow + 1, 7).Value = "Amount";
        worksheet.Cell(currentRow + 1, 8).Value = "300%";
        worksheet.Cell(currentRow + 1, 9).Value = "Amount";
        worksheet.Cell(currentRow + 1, 10).Value = "400%";
        worksheet.Cell(currentRow + 1, 11).Value = "Amount";
        worksheet.Cell(currentRow, 12).Value = "Total OT";
        worksheet.Cell(currentRow, 13).Value = "Total Amount";
        worksheet.Cell(currentRow, 14).Value = "Schedule Overtime";
        worksheet.Cell(currentRow + 1, 14).Value = "150%";
        worksheet.Cell(currentRow + 1, 15).Value = "Amount";
        worksheet.Cell(currentRow + 1, 16).Value = "200%";
        worksheet.Cell(currentRow + 1, 17).Value = "Amount";
        worksheet.Cell(currentRow + 1, 18).Value = "300%";
        worksheet.Cell(currentRow + 1, 19).Value = "Amount";
        worksheet.Cell(currentRow + 1, 20).Value = "400%";
        worksheet.Cell(currentRow + 1, 21).Value = "Amount";
        worksheet.Cell(currentRow, 22).Value = "Total OT";
        worksheet.Cell(currentRow, 23).Value = "Total Amount";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 28.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM";
        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 3; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 11.29;
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0.0#_);(#,##0);\"-\"";
            worksheet.Column(icol).Style.Alignment.Horizontal = icol % 2 == 1 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Center;
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "D" || ccnm == "N")
            {
                int xplus = 7;
                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "2:" + ccnmr + "2").Merge();
            }

            for (int z = 0; z < 2; z++)
            {
                worksheet.Row(currentRow + z).Height = 15;
                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.WrapText = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        var dataRow = currentRow + 2;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow, 1).Value = row.Payym;
            worksheet.Cell(dataRow, 2).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 3).Value = row.Basic_OT;
            worksheet.Cell(dataRow, 4).Value = row.Exp_OT150_Hrs;
            worksheet.Cell(dataRow, 5).Value = row.Exp_OT150_Amt;
            worksheet.Cell(dataRow, 6).Value = row.Exp_OT200_Hrs;
            worksheet.Cell(dataRow, 7).Value = row.Exp_OT200_Amt;
            worksheet.Cell(dataRow, 8).Value = row.Exp_OT300_Hrs;
            worksheet.Cell(dataRow, 9).Value = row.Exp_OT300_Amt;
            worksheet.Cell(dataRow, 10).Value = row.Exp_OT400_Hrs;
            worksheet.Cell(dataRow, 11).Value = row.Exp_OT400_Amt;
            worksheet.Cell(dataRow, 12).Value = row.Exp_OTTot_Hrs;
            worksheet.Cell(dataRow, 13).Value = row.Exp_OTTot_Amt;
            worksheet.Cell(dataRow, 14).Value = row.Act_OT150_Hrs;
            worksheet.Cell(dataRow, 15).Value = row.Act_OT150_Amt;
            worksheet.Cell(dataRow, 16).Value = row.Act_OT200_Hrs;
            worksheet.Cell(dataRow, 17).Value = row.Act_OT200_Amt;
            worksheet.Cell(dataRow, 18).Value = row.Act_OT300_Hrs;
            worksheet.Cell(dataRow, 19).Value = row.Act_OT300_Amt;
            worksheet.Cell(dataRow, 20).Value = row.Act_OT400_Hrs;
            worksheet.Cell(dataRow, 21).Value = row.Act_OT400_Amt;
            worksheet.Cell(dataRow, 22).Value = row.Act_OTTot_Hrs;
            worksheet.Cell(dataRow, 23).Value = row.Act_OTTot_Amt;

            if (row.Dept_Name != "Total")
            {
                if (row.Diff_OT_150_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 4).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 14).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 4).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 14).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_200_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 6).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 16).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 6).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 16).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_300_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 8).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 18).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 8).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 18).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_400_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 10).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 20).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 10).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 20).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }
            }

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }

    public async Task<XLWorkbook> OTSummaryReportOrgExportExcelAsync(XLWorkbook workbook, OTSummaryReportOrgFileRequestDTO otSumOrgDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W", "X", "Y" };

        var worksheet = workbook.Worksheets.Add("OT - Summary Report By Org");
        var data = otSumOrgDTO.DocumentFiles;
        //var payym = Convert.ToDateTime(data.Max(obj => obj.Payym));

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + otSumOrgDTO.PunchDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + otSumOrgDTO.PunchDate2.ToString("yyyy-MM-dd");

        worksheet.Cell(currentRow, 1).Value = "Period";
        worksheet.Cell(currentRow, 2).Value = "Dept Name";
        worksheet.Cell(currentRow, 3).Value = "Org Code";
        worksheet.Cell(currentRow, 4).Value = "Org Name";
        worksheet.Cell(currentRow, 5).Value = "Basic OT";
        worksheet.Cell(currentRow, 6).Value = "Expect Overtime";
        worksheet.Cell(currentRow + 1, 6).Value = "150%";
        worksheet.Cell(currentRow + 1, 7).Value = "Amount";
        worksheet.Cell(currentRow + 1, 8).Value = "200%";
        worksheet.Cell(currentRow + 1, 9).Value = "Amount";
        worksheet.Cell(currentRow + 1, 10).Value = "300%";
        worksheet.Cell(currentRow + 1, 11).Value = "Amount";
        worksheet.Cell(currentRow + 1, 12).Value = "400%";
        worksheet.Cell(currentRow + 1, 13).Value = "Amount";
        worksheet.Cell(currentRow, 14).Value = "Total OT";
        worksheet.Cell(currentRow, 15).Value = "Total Amount";
        worksheet.Cell(currentRow, 16).Value = "Schedule Overtime";
        worksheet.Cell(currentRow + 1, 16).Value = "150%";
        worksheet.Cell(currentRow + 1, 17).Value = "Amount";
        worksheet.Cell(currentRow + 1, 18).Value = "200%";
        worksheet.Cell(currentRow + 1, 19).Value = "Amount";
        worksheet.Cell(currentRow + 1, 20).Value = "300%";
        worksheet.Cell(currentRow + 1, 21).Value = "Amount";
        worksheet.Cell(currentRow + 1, 22).Value = "400%";
        worksheet.Cell(currentRow + 1, 23).Value = "Amount";
        worksheet.Cell(currentRow, 24).Value = "Total OT";
        worksheet.Cell(currentRow, 25).Value = "Total Amount";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 28.29;
        worksheet.Column(3).Width = 15.29;
        worksheet.Column(4).Width = 30.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM";
        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 5; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 11.29;
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0.0#_);(#,##0);\"-\"";
            worksheet.Column(icol).Style.Alignment.Horizontal = icol % 2 == 1 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Center;
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "F" || ccnm == "P")
            {
                int xplus = 7;
                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "2:" + ccnmr + "2").Merge();
            }

            for (int z = 0; z < 2; z++)
            {
                worksheet.Row(currentRow + z).Height = 15;
                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.WrapText = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }

        var dataRow = currentRow + 2;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow, 1).Value = row.Payym;
            worksheet.Cell(dataRow, 2).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 3).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 4).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 5).Value = row.Basic_OT;
            worksheet.Cell(dataRow, 6).Value = row.Exp_OT150_Hrs;
            worksheet.Cell(dataRow, 7).Value = row.Exp_OT150_Amt;
            worksheet.Cell(dataRow, 8).Value = row.Exp_OT200_Hrs;
            worksheet.Cell(dataRow, 9).Value = row.Exp_OT200_Amt;
            worksheet.Cell(dataRow, 10).Value = row.Exp_OT300_Hrs;
            worksheet.Cell(dataRow, 11).Value = row.Exp_OT300_Amt;
            worksheet.Cell(dataRow, 12).Value = row.Exp_OT400_Hrs;
            worksheet.Cell(dataRow, 13).Value = row.Exp_OT400_Amt;
            worksheet.Cell(dataRow, 14).Value = row.Exp_OTTot_Hrs;
            worksheet.Cell(dataRow, 15).Value = row.Exp_OTTot_Amt;
            worksheet.Cell(dataRow, 16).Value = row.Act_OT150_Hrs;
            worksheet.Cell(dataRow, 17).Value = row.Act_OT150_Amt;
            worksheet.Cell(dataRow, 18).Value = row.Act_OT200_Hrs;
            worksheet.Cell(dataRow, 19).Value = row.Act_OT200_Amt;
            worksheet.Cell(dataRow, 20).Value = row.Act_OT300_Hrs;
            worksheet.Cell(dataRow, 21).Value = row.Act_OT300_Amt;
            worksheet.Cell(dataRow, 22).Value = row.Act_OT400_Hrs;
            worksheet.Cell(dataRow, 23).Value = row.Act_OT400_Amt;
            worksheet.Cell(dataRow, 24).Value = row.Act_OTTot_Hrs;
            worksheet.Cell(dataRow, 25).Value = row.Act_OTTot_Amt;

            if (row.Dept_Name != "Total")
            {
                if (row.Diff_OT_150_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 6).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 16).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 6).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 16).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_200_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 8).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 18).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 8).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 18).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_300_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 10).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 20).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 10).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 20).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }

                if (row.Diff_OT_400_Hrs == 1)
                {
                    worksheet.Cell(dataRow, 12).Style.Font.FontColor = XLColor.White;
                    worksheet.Cell(dataRow, 22).Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(dataRow, 12).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                    worksheet.Cell(dataRow, 22).Style.Fill.BackgroundColor = XLColor.FromArgb(225, 92, 75);
                }
            }

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;
        
        return workbook;
    }
}