using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.TLData.SalaryClaimRecap.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.TLData;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.TLData;

public class SalaryClaimRecapService : ISalaryClaimRecapService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public SalaryClaimRecapService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SalaryClaimRecapDTO>> GetSalaryClaimRecapByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        var salClaimRecap = await _unitOfWorkDp.SalaryClaimRecapRepository
            .GetSalaryClaimRecapByParamAsync(salClaReqDTO);

        var data = _mapper.Map<IEnumerable<SalaryClaimRecapDTO>>(salClaimRecap);
        return data;
    }

    public async Task<IEnumerable<SalaryClaimRecapTotDTO>> GetSalaryClaimRecapTotByParamAsync(SalaryClaimRecapRequestDTO salClaReqDTO)
    {
        var salClaimRecap = await _unitOfWorkDp.SalaryClaimRecapRepository
            .GetSalaryClaimRecapTotByParamAsync(salClaReqDTO);

        var data = _mapper.Map<IEnumerable<SalaryClaimRecapTotDTO>>(salClaimRecap);
        return data;
    }

    public async Task<XLWorkbook> SalaryClaimRecapExportExcelAsync(XLWorkbook workbook, SalaryClaimRecapFileRequestDTO salClaReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O" };

        var worksheet = workbook.Worksheets.Add("Salary Claim Recapitulation");
        var data = salClaReqDTO.DocumentFiles;
        string hrStatus = "";

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 2;

        switch (salClaReqDTO.HRStatus)
        {
            case "A":
                hrStatus = "Incumbent";
                break;
            case "I":
                hrStatus = "Retirement";
                break;
            default:
                hrStatus = "All Status";
                break;
        }

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + Convert.ToDateTime(salClaReqDTO.Ppayym).ToString("yyyy MMMM") +
                                              $"{Environment.NewLine + hrStatus}";

        worksheet.Cell(currentRow, 1).Value = "SC Period";
        worksheet.Cell(currentRow, 2).Value = "Emp No";
        worksheet.Cell(currentRow, 3).Value = "Emp Name";
        worksheet.Cell(currentRow, 4).Value = "Dept Name";
        worksheet.Cell(currentRow, 5).Value = "Org Code";
        worksheet.Cell(currentRow, 6).Value = "Org Name";
        worksheet.Cell(currentRow, 7).Value = "Gender";
        worksheet.Cell(currentRow, 8).Value = "Job Position";
        worksheet.Cell(currentRow, 9).Value = "HR Status";
        worksheet.Cell(currentRow, 10).Value = "SC Date";
        worksheet.Cell(currentRow, 11).Value = "Count";
        worksheet.Cell(currentRow, 12).Value = "Basic Salary";
        worksheet.Cell(currentRow, 13).Value = "Total";
        worksheet.Cell(currentRow, 14).Value = "SC Type";
        worksheet.Cell(currentRow, 15).Value = "Description";

        worksheet.Column(1).Width = 13.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 20.29;
        worksheet.Column(9).Width = 10.29;
        worksheet.Column(10).Width = 20.29;
        worksheet.Column(11).Width = 7;
        worksheet.Column(12).Width = 11.29;
        worksheet.Column(13).Width = 11.29;
        worksheet.Column(14).Width = 20.29;
        worksheet.Column(15).Width = 30.29;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();

        worksheet.Row(1).Height = 30.29;
        worksheet.Row(1).Style.Font.Bold = true;
        //worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Column(12).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";
        worksheet.Column(13).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";
        
        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        
        worksheet.Column(12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        worksheet.Column(13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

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
            worksheet.Cell(dataRow, 1).Value = row.SC_Period;
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Gender;
            worksheet.Cell(dataRow, 8).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 9).Value = row.Hr_Status_Nm;
            worksheet.Cell(dataRow, 10).Value = row.SC_Date;
            worksheet.Cell(dataRow, 11).Value = row.DayCnt;
            worksheet.Cell(dataRow, 12).Value = row.Base1_Amt;
            worksheet.Cell(dataRow, 13).Value = row.Total_Amt;
            worksheet.Cell(dataRow, 14).Value = row.SCType_Nm;
            worksheet.Cell(dataRow, 15).Value = row.Description;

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