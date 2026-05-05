using AutoMapper;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.Retirement.RetireData.RetirementSummary.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.Retirement.RetireData;
using A = DocumentFormat.OpenXml.Drawing;
using C = DocumentFormat.OpenXml.Drawing.Charts;
using FromMarker = DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker;
using ToMarker = DocumentFormat.OpenXml.Drawing.Spreadsheet.ToMarker;

namespace HRReportServer.Services.Transactions.ReportData.WorkfAdmin.Retirement.RetireData;

public class RetirementSummaryService : IRetirementSummaryService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public RetirementSummaryService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<RetirementSummaryClassDTO>> GetRetirementSummaryClassByParamAsync(RetirementSumRequestDTO retireSumDTO)
    {
        var retSumClass = await _unitOfWorkDp.RetirementSummaryRepository
            .GetRetirementSummaryClassByParamAsync(retireSumDTO);

        var data = _mapper.Map<IEnumerable<RetirementSummaryClassDTO>>(retSumClass);
        return data;
    }

    public async Task<IEnumerable<RetirementSummaryClassEmpDTO>> GetRetirementSummaryClassEmpByParamAsync(RetirementSumClassEmpRequestDTO retireSumDTO)
    {
        var retSumClassEmp = await _unitOfWorkDp.RetirementSummaryRepository
            .GetRetirementSummaryClassEmpByParamAsync(retireSumDTO);

        var data = _mapper.Map<IEnumerable<RetirementSummaryClassEmpDTO>>(retSumClassEmp);
        return data;
    }

    public async Task<IEnumerable<RetirementSummaryOrgDTO>> GetRetirementSummaryOrgByParamAsync(RetirementSumOrgRequestDTO retireSumOrgDTO)
    {
        var retSumOrg = await _unitOfWorkDp.RetirementSummaryRepository
            .GetRetirementSummaryOrgByParamAsync(retireSumOrgDTO);

        var data = _mapper.Map<IEnumerable<RetirementSummaryOrgDTO>>(retSumOrg);
        return data;
    }

    public async Task<IEnumerable<RetirementSummaryOrgEmpDTO>> GetRetirementSummaryOrgEmpByParamAsync(RetirementSumOrgEmpRequestDTO retireSumOrgDTO)
    {
        var retSumOrgEmp = await _unitOfWorkDp.RetirementSummaryRepository
            .GetRetirementSummaryOrgEmpByParamAsync(retireSumOrgDTO);

        var data = _mapper.Map<IEnumerable<RetirementSummaryOrgEmpDTO>>(retSumOrgEmp);
        return data;
    }

    public async Task<XLWorkbook> RetirementSummaryClassExportExcelAsync(XLWorkbook workbook, RetirementSumClassFileRequestDTO retireSumClassDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };

        var worksheet = workbook.Worksheets.Add("Retirement Summary Class");
        var data = retireSumClassDTO.DocumentFiles;

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + retireSumClassDTO.RetireDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + retireSumClassDTO.RetireDate2.ToString("yyyy-MM-dd");

        worksheet.Cell(currentRow, 7).Value = "Retire Classification";
        worksheet.Cell(currentRow, 8).Value = "Count";
        worksheet.Cell(currentRow, 9).Value = "Ratio %";
        worksheet.Cell(currentRow, 10).Value = "Man Power";

        worksheet.Column(7).Width = 30.29;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        for (int icol = 8; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 8.29;
            worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            if (icol % 2 == 0)
                worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";
        }

        for (int x = 6; x < cellIdx + 1; x++)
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
            worksheet.Cell(dataRow, 7).Value = row.Retire_Rsn_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Cnt;
            worksheet.Cell(dataRow, 9).Value = row.Ratio;
            worksheet.Cell(dataRow, 10).Value = row.Man_Pwr;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }

    public async Task<XLWorkbook> RetirementSummaryClassEmpExportExcelAsync(XLWorkbook workbook, RetirementSumClassEmpFileRequestDTO retireSumClassDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I" };

        var worksheet = workbook.Worksheets.Add("Retirement Summary Class List");
        var data = retireSumClassDTO.DocumentFiles;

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
        worksheet.Cell(currentRow, 9).Value = "Retirement Name";

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 20.29;
        worksheet.Column(9).Width = 36.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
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
            worksheet.Cell(dataRow, 1).Value = row.Retire_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Retire_Dt;
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Gender;
            worksheet.Cell(dataRow, 8).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 9).Value = row.Retire_Rsn_Nm;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }

    public async Task<XLWorkbook> RetirementSummaryOrgExportExcelAsync(XLWorkbook workbook, RetirementSumOrgFileRequestDTO retireSumOrgDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H" };

        var worksheet = workbook.Worksheets.Add("Retirement Summary Org");
        var data = retireSumOrgDTO.DocumentFiles;

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + retireSumOrgDTO.RetireDate1.ToString("yyyy-MM-dd") +
                                           " ~ " + retireSumOrgDTO.RetireDate2.ToString("yyyy-MM-dd");

        worksheet.Cell(currentRow, 7).Value = "Org Name";
        worksheet.Cell(currentRow, 8).Value = "Count";

        worksheet.Column(7).Width = 30.29;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("G1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        for (int icol = 8; icol <= cellIdx + 1; icol++)
        {
            worksheet.Column(icol).Width = 8.29;
            worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            if (icol % 2 == 0)
                worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";
        }

        for (int x = 6; x < cellIdx + 1; x++)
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
            worksheet.Cell(dataRow, 7).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 8).Value = row.Cnt;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("G" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;
        
        return workbook;
    }

    public async Task<XLWorkbook> RetirementSummaryOrgEmpExportExcelAsync(XLWorkbook workbook, RetirementSumOrgEmpFileRequestDTO retireSumOrgDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H" };

        var worksheet = workbook.Worksheets.Add("Retirement Summary Org List");
        var data = retireSumOrgDTO.DocumentFiles;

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

        worksheet.Column(1).Width = 10.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 20.29;

        worksheet.Column(1).Style.DateFormat.Format = "yyyy-MM-dd";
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
            worksheet.Cell(dataRow, 1).Value = row.Retire_Dt.ToString() == "0001/01/01 00:00:00" ? "" : row.Retire_Dt;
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

    public void RetirementSummaryClassExportExcel1Async(Stream stream, RetirementSumClassFileRequestDTO retireSumClassDTO)
    {
        using (SpreadsheetDocument document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
        {
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            // Create styles
            WorkbookStylesPart stylesPart = CreateStylesPart(workbookPart);

            // Create worksheet
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet(new SheetData());
            SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

            // Add title row (merged across columns A-D)
            Row titleRow = new Row() { RowIndex = 1, Height = 30.29, CustomHeight = true };
            Cell titleCell = new Cell()
            {
                CellReference = "A1",
                DataType = CellValues.String,
                CellValue = new CellValue($"Retirement Summary - Classification {Environment.NewLine}" +
                                          "Period : " + retireSumClassDTO.RetireDate1.ToString("yyyy-MM-dd") +
                                                " ~ " + retireSumClassDTO.RetireDate2.ToString("yyyy-MM-dd")),
                StyleIndex = 1
            };
            titleRow.Append(titleCell);
            sheetData.Append(titleRow);

            // Merge cells A1:D1 for title
            MergeCells(worksheetPart, "A1", "O1");
            ApplyBorderToRange(worksheetPart, "A1:O1", stylesPart);

            // Add header row with merged cells
            Row headerRow = new Row() { RowIndex = 2, Height = 15, CustomHeight = true };
            
            // Column headers
            string[] headers = { "Retire Classification", "Count", "Ratio %", "Man Power" };
            string[] cellRefs = { "L2", "M2", "N2", "O2" };
            
            for (int i = 0; i < headers.Length; i++)
            {
                if (!string.IsNullOrEmpty(headers[i]))
                {
                    Cell headerCell = new Cell()
                    {
                        CellReference = cellRefs[i],
                        DataType = CellValues.String,
                        CellValue = new CellValue(headers[i]),
                        StyleIndex = 2
                    };
                    headerRow.Append(headerCell);
                }
            }
            sheetData.Append(headerRow);

            // Add empty row
            Row emptyRow = new Row() { RowIndex = 3, Height = 15, CustomHeight = true };
            sheetData.Append(emptyRow);

            // Merge header cells B3:C3 and D3:E3
            MergeCells(worksheetPart, "L2", "L3");
            MergeCells(worksheetPart, "M2", "M3");
            MergeCells(worksheetPart, "N2", "N3");
            MergeCells(worksheetPart, "O2", "O3");

            ApplyBorderToRange(worksheetPart, "L2:O3", stylesPart);

            int ix = 0;
            var data = retireSumClassDTO.DocumentFiles;
            foreach (var row in data)
            {
                Row dataRow = new Row() { RowIndex = (uint)(ix + 4), Height = 15, CustomHeight = true };
                
                uint stylIdx1 = 0;
                uint stylIdx2 = 0;

                if (row.Retire_Rsn_Nm.Equals("Total")) stylIdx1 = 4; else stylIdx1 = 2;
                if (row.Retire_Rsn_Nm.Equals("Total")) stylIdx2 = 4; else stylIdx2 = 3;

                Cell cell1 = new Cell()
                {
                    CellReference = GetCellReference(ix + 4, 12),
                    DataType = CellValues.String,
                    CellValue = new CellValue(row.Retire_Rsn_Nm),
                    StyleIndex = stylIdx1
                };

                Cell cell2 = new Cell()
                {
                    CellReference = GetCellReference(ix + 4, 13),
                    DataType = CellValues.Number,
                    CellValue = new CellValue(row.Cnt ?? 0),
                    StyleIndex = stylIdx2
                };

                Cell cell3 = new Cell()
                {
                    CellReference = GetCellReference(ix + 4, 14),
                    DataType = CellValues.Number,
                    CellValue = new CellValue(row.Ratio ?? 0),
                    StyleIndex = stylIdx2
                };

                Cell cell4 = new Cell()
                {
                    CellReference = GetCellReference(ix + 4, 15),
                    DataType = CellValues.Number,
                    CellValue = new CellValue(row.Man_Pwr ?? 0),
                    StyleIndex = stylIdx2
                };

                dataRow.Append(cell1);
                dataRow.Append(cell2);
                dataRow.Append(cell3);
                dataRow.Append(cell4);
                sheetData.Append(dataRow);
                ix = ix + 1;
            }

            // Set column widths
            Columns columns = new Columns();
            columns.Append(new Column() { Min = 12, Max = 12, Width = 34, CustomWidth = true });
            columns.Append(new Column() { Min = 13, Max = 13, Width = 11, CustomWidth = true });
            columns.Append(new Column() { Min = 14, Max = 14, Width = 11, CustomWidth = true });
            columns.Append(new Column() { Min = 15, Max = 15, Width = 12, CustomWidth = true });
            worksheetPart.Worksheet.InsertAt(columns, 0);

            // Create sheets
            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet()
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Retirement Summary Class"
            };
            sheets.Append(sheet);

            // Create the bar chart
            AddBarChart(worksheetPart, data.Count());

            workbookPart.Workbook.Save();
        }
    }

    private static WorkbookStylesPart CreateStylesPart(WorkbookPart workbookPart)
    {
        WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = new Stylesheet();

        // Fonts
        stylesPart.Stylesheet.Fonts = new Fonts() { Count = 2 };
        stylesPart.Stylesheet.Fonts.Append(new Font(
            new Bold(),
            new FontSize() { Val = 8.5 },
            new FontName() { Val = "Calibri" }
        ));
        stylesPart.Stylesheet.Fonts.Append(new Font(
            new FontSize() { Val = 8.5 },
            new FontName() { Val = "Calibri" }
        ));

        // Fills
        stylesPart.Stylesheet.Fills = new Fills() { Count = 3 };
        stylesPart.Stylesheet.Fills.Append(new Fill(
            new PatternFill() { PatternType = PatternValues.None }
        ));
        stylesPart.Stylesheet.Fills.Append(new Fill(
            new PatternFill() { PatternType = PatternValues.None }
        ));
        stylesPart.Stylesheet.Fills.Append(new Fill(
            new PatternFill()
            { 
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor() { Rgb = "FFDFE7DE" },
                BackgroundColor = new BackgroundColor() { Indexed = 64 }
            }
        ));

        // Borders
        stylesPart.Stylesheet.Borders = new Borders() { Count = 4 };
        stylesPart.Stylesheet.Borders.Append(new Border()); // Index 0 - Default (no border)
        stylesPart.Stylesheet.Borders.Append(new Border()); // Index 1 - no borders
        stylesPart.Stylesheet.Borders.Append(new Border( // Index 2 - all borders
            new LeftBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new RightBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new TopBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new BottomBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new DiagonalBorder()
        ));
        stylesPart.Stylesheet.Borders.Append(new Border( // Index 3 - all borders
            new LeftBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new RightBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new TopBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thin },
            new BottomBorder(new Color() { Rgb = "FF9CAB9B" }) { Style = BorderStyleValues.Thick },
            new DiagonalBorder()
        ));

        // CellStyleFormats
        stylesPart.Stylesheet.CellStyleFormats = new CellStyleFormats() { Count = 1 };
        stylesPart.Stylesheet.CellStyleFormats.Append(new CellFormat());

        // CellFormats
        stylesPart.Stylesheet.CellFormats = new CellFormats() { Count = 6 };
        
        // Default (index 0)
        stylesPart.Stylesheet.CellFormats.Append(new CellFormat());
        
        // Title style with center alignment (index 1)
        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 0,
            FillId = 0,
            BorderId = 2,
            ApplyFont = true,
            ApplyFill = true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            { 
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });

        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 1,
            BorderId = 2,
            ApplyFont = true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            {
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });

        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 1,
            BorderId = 2,
            ApplyFont = true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });

        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 0,
            FillId = 2,
            BorderId = 3,
            ApplyFont = true,
            ApplyFill = true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });

        stylesPart.Stylesheet.Save();
        return stylesPart;
    }

    public static void MergeCells(WorksheetPart worksheetPart, string cellReference)
    {
        Worksheet worksheet = worksheetPart.Worksheet;
        
        // Get or create MergeCells element
        MergeCells mergeCells = worksheet.Elements<MergeCells>().FirstOrDefault();
        if (mergeCells == null)
        {
            mergeCells = new MergeCells();
            
            // Insert MergeCells after SheetData
            worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
        }

        // Create new MergeCell
        MergeCell mergeCell = new MergeCell() { Reference = new StringValue(cellReference) };
        mergeCells.Append(mergeCell);
        
        // Update count
        mergeCells.Count = (uint)mergeCells.ChildElements.Count;
    }

    // 2. Merge cells by specifying start and end cell references
    public static void MergeCells(WorksheetPart worksheetPart, string startCell, string endCell)
    {
        string cellReference = $"{startCell}:{endCell}";
        MergeCells(worksheetPart, cellReference);
    }

    // 3. Merge cells by row and column numbers
    public static void MergeCellsByRowCol(WorksheetPart worksheetPart, 
        int startRow, int startCol, int endRow, int endCol)
    {
        string startCell = GetCellReference(startRow, startCol);
        string endCell = GetCellReference(endRow, endCol);
        MergeCells(worksheetPart, startCell, endCell);
    }

    private static string GetCellReference(int row, int col)
    {
        return GetColumnName(col) + row;
    }

    private static string GetColumnName(int columnNumber)
    {
        string columnName = "";
        while (columnNumber > 0)
        {
            int modulo = (columnNumber - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            columnNumber = (columnNumber - modulo) / 26;
        }
        return columnName;
    }

    public static void ApplyBorderToRange(WorksheetPart worksheetPart, string cellReference, WorkbookStylesPart stylesPart)
    {
        Worksheet worksheet = worksheetPart.Worksheet;
        SheetData sheetData = worksheet.Elements<SheetData>().First();
        
        // Parse cell reference (e.g., "A1:C3")
        string[] rangeParts = cellReference.Split(':');
        string startCell = rangeParts[0];
        string endCell = rangeParts.Length > 1 ? rangeParts[1] : startCell;
        
        // Get or create border style
        uint borderStyleIndex = CreateBorderStyle(stylesPart);
        
        // Apply to all cells in range
        foreach (var cell in GetCellsInRange(sheetData, startCell, endCell))
        {
            cell.StyleIndex = borderStyleIndex;
        }
    }

    public static uint CreateBorderStyle(WorkbookStylesPart stylesPart)
    {
        Stylesheet stylesheet = stylesPart.Stylesheet;

        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 0,
            FillId = 0,
            BorderId = 2,
            ApplyFont = true,
            ApplyFill= true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            { 
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            }
        });

        stylesPart.Stylesheet.CellFormats.Append(new CellFormat()
        {
            FontId = 0,
            FillId = 2,
            BorderId = 2,
            ApplyFont = true,
            ApplyFill= true,
            ApplyBorder = true,
            ApplyAlignment = true,
            Alignment = new Alignment() 
            { 
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center
            }
        });  
        
        // Add to cell formats
        CellFormats cellFormats = stylesheet.CellFormats;
        uint styleIndex = (uint)cellFormats.Count++ - 1;
        
        stylesheet.Save();
        
        return styleIndex;
    }

    public static IEnumerable<Cell> GetCellsInRange(SheetData sheetData, string startCell, string endCell)
    {
        // Parse coordinates
        var startCoords = ParseCellReference(startCell);
        var endCoords = ParseCellReference(endCell);
        
        for (uint row = startCoords.row; row <= endCoords.row; row++)
        {
            Row rowElement = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == row);
            if (rowElement == null)
            {
                rowElement = new Row() { RowIndex = row };
                sheetData.Append(rowElement);
            }
            
            for (int col = startCoords.col; col <= endCoords.col; col++)
            {
                string cellRef = GetColumnName(col) + row;
                Cell cell = rowElement.Elements<Cell>().FirstOrDefault(c => c.CellReference == cellRef);
                
                if (cell == null)
                {
                    cell = new Cell() { CellReference = cellRef };
                    rowElement.Append(cell);
                }
                
                yield return cell;
            }
        }
    }

    public static (uint row, int col) ParseCellReference(string cellRef)
    {
        string colPart = new string(cellRef.TakeWhile(char.IsLetter).ToArray());
        string rowPart = new string(cellRef.SkipWhile(char.IsLetter).ToArray());
        
        return (uint.Parse(rowPart), GetColumnIndex(colPart));
    }

    public static int GetColumnIndex(string columnName)
    {
        int index = 0;
        for (int i = 0; i < columnName.Length; i++)
        {
            index *= 26;
            index += (columnName[i] - 'A' + 1);
        }
        return index;
    }

    private void AddBarChart(WorksheetPart worksheetPart, int dataCount)
    {
        // Add drawing part
        var drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();
        worksheetPart.Worksheet.Append(new Drawing
        {
            Id = worksheetPart.GetIdOfPart(drawingsPart)
        });

        drawingsPart.WorksheetDrawing = new WorksheetDrawing();

        // Add chart part
        var chartPart = drawingsPart.AddNewPart<ChartPart>();
        
        // Create chart space
        var chartSpace = new C.ChartSpace();
        chartSpace.Append(new C.Date1904 { Val = false });
        chartSpace.Append(new C.EditingLanguage { Val = "en-US" });
        chartSpace.Append(new C.RoundedCorners { Val = false });

        var chart = chartSpace.AppendChild(new C.Chart());
        chart.Append(new C.Style() { Val = 2 });
        
        // Add title
        var title = chart.AppendChild(new C.Title());
        var chartText = title.AppendChild(new C.ChartText());
        var richText = chartText.AppendChild(new C.RichText());
        var bodyProperties = richText.AppendChild(new A.BodyProperties());
        var listStyle = richText.AppendChild(new A.ListStyle());
        var paragraph = richText.AppendChild(new A.Paragraph());
        var paragraphProperties = paragraph.AppendChild(new A.ParagraphProperties());
        paragraphProperties.Append(new A.DefaultRunProperties());
        var run = paragraph.AppendChild(new A.Run());
        run.Append(new A.RunProperties { Language = "en-US" });
        run.Append(new A.Text { Text = "Retirement Summary - Classification" });

        title.Append(new C.Layout());

        // Create plot area
        var plotArea = chart.AppendChild(new C.PlotArea());
        plotArea.Append(new C.Layout());

        var layout = plotArea.Elements<C.Layout>().First();
        var manualLayout = new C.ManualLayout(
            new C.LayoutTarget() { Val = C.LayoutTargetValues.Inner },
            new C.LeftMode() { Val = C.LayoutModeValues.Edge },
            new C.TopMode() { Val = C.LayoutModeValues.Edge },
            new C.Left() { Val = 0.2 },  // 20% from left
            new C.Top() { Val = 0.15 },   // 15% from top
            new C.Width() { Val = 0.75 }, // 75% width
            new C.Height() { Val = 0.7 } // 70% height
        );
        layout.Append(manualLayout);

        // Create bar chart
        var barChart = plotArea.AppendChild(new C.BarChart());
        barChart.Append(new C.BarDirection { Val = C.BarDirectionValues.Bar });
        barChart.Append(new C.BarGrouping { Val = C.BarGroupingValues.Clustered });
        barChart.Append(new C.VaryColors { Val = false });

        // Create chart series
        var series = barChart.AppendChild(new C.BarChartSeries());
        series.Append(new C.Index { Val = 0 });
        series.Append(new C.Order { Val = 0 });

        // Series text (legend label)
        var seriesText = series.AppendChild(new C.SeriesText());
        seriesText.Append(new C.NumericValue { Text = "Retirement Classification" });

        // Apply chart colors
        var shapeProperties = series.AppendChild(new C.ChartShapeProperties());
        var solidFill = shapeProperties.AppendChild(new A.SolidFill());
        solidFill.Append(new A.RgbColorModelHex { Val = "4472C4" }); // Blue color

        // Category axis data (X-axis labels)
        var catAxisData = series.AppendChild(new C.CategoryAxisData());
        var stringReference = catAxisData.AppendChild(new C.StringReference());
        stringReference.Append(new C.Formula { Text = $"'Ratio Data'!$A$2:$A${dataCount + 1}" });

        // Values (Y-axis data)
        var values = series.AppendChild(new C.Values());
        var numberReference = values.AppendChild(new C.NumberReference());
        numberReference.Append(new C.Formula { Text = $"'Ratio Data'!$B$2:$B${dataCount + 1}" });

        // Axis IDs
        barChart.Append(new C.AxisId { Val = 48650112 });
        barChart.Append(new C.AxisId { Val = 48672768 });

        // Category Axis (X-axis)
        var catAxis = plotArea.AppendChild(new C.CategoryAxis());
        catAxis.Append(new C.AxisId { Val = 48650112 });
        var catAxisScaling = catAxis.AppendChild(new C.Scaling());
        catAxisScaling.Append(new C.Orientation { Val = C.OrientationValues.MinMax });
        catAxis.Append(new C.AxisPosition { Val = C.AxisPositionValues.Bottom });
        catAxis.Append(new C.TickLabelPosition { Val = C.TickLabelPositionValues.NextTo });
        catAxis.Append(new C.CrossingAxis { Val = 48672768 });
        catAxis.Append(new C.Crosses { Val = C.CrossesValues.AutoZero });
        catAxis.Append(new C.AutoLabeled { Val = true });
        catAxis.Append(new C.LabelAlignment { Val = C.LabelAlignmentValues.Center });

        // Value Axis (Y-axis)
        var valAxis = plotArea.AppendChild(new C.ValueAxis());
        valAxis.Append(new C.AxisId { Val = 48672768 });
        var valAxisScaling = valAxis.AppendChild(new C.Scaling());
        valAxisScaling.Append(new C.Orientation { Val = C.OrientationValues.MinMax });
        valAxis.Append(new C.AxisPosition { Val = C.AxisPositionValues.Left });
        valAxis.Append(new C.MajorGridlines());
        valAxis.Append(new C.NumberingFormat
        {
            FormatCode = "#,##0",
            SourceLinked = true
        });
        valAxis.Append(new C.TickLabelPosition { Val = C.TickLabelPositionValues.NextTo });
        valAxis.Append(new C.CrossingAxis { Val = 48650112 });
        valAxis.Append(new C.Crosses { Val = C.CrossesValues.AutoZero });
        valAxis.Append(new C.CrossBetween { Val = C.CrossBetweenValues.Between });

        // Legend
        var legend = chart.AppendChild(new C.Legend());
        legend.Append(new C.LegendPosition { Val = C.LegendPositionValues.Bottom });
        legend.Append(new C.Layout());

        chart.Append(new C.PlotVisibleOnly { Val = true });
        chart.Append(new C.DisplayBlanksAs { Val = C.DisplayBlanksAsValues.Gap });

        // Position chart on worksheet
        var twoCellAnchor = drawingsPart.WorksheetDrawing.AppendChild(new TwoCellAnchor());
        
        // Start position (column D, row 2)
        twoCellAnchor.Append(new FromMarker(
            new ColumnId("0"),
            new ColumnOffset("0"),
            new RowId("1"),
            new RowOffset("0")
        ));

        // End position (column M, row 20)
        twoCellAnchor.Append(new ToMarker(
            new ColumnId("10"),
            new ColumnOffset("0"),
            new RowId("19"),
            new RowOffset("0")
        ));

        var graphicFrame = twoCellAnchor.AppendChild(new GraphicFrame());
        graphicFrame.Macro = "";
        graphicFrame.Append(new NonVisualGraphicFrameProperties(
            new NonVisualDrawingProperties { Id = 2, Name = "Sales Chart" },
            new NonVisualGraphicFrameDrawingProperties()
        ));

        graphicFrame.Append(new Transform(
            new A.Offset { X = 0, Y = 0 },
            new A.Extents { Cx = 0, Cy = 0 }
        ));

        var graphic = graphicFrame.AppendChild(new A.Graphic());
        var graphicData = graphic.AppendChild(new A.GraphicData
        {
            Uri = "http://schemas.openxmlformats.org/drawingml/2006/chart"
        });
        graphicData.Append(new C.ChartReference
        {
            Id = drawingsPart.GetIdOfPart(chartPart)
        });

        twoCellAnchor.Append(new ClientData());

        // Save chart
        chartPart.ChartSpace = chartSpace;
        chartPart.ChartSpace.Save();
    }
}