using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Services.Transactions.ReportData.Payroll.PayrollReport;

public class SeveranceByTeamService : ISeveranceByTeamService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public SeveranceByTeamService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SeveranceByTeamDTO>> GetSeveranceTeamByParamAsync(SeveranceRequestDTO sevReportReqDTO)
    {
        var sevTeam = await _unitOfWorkDp.SeveranceByTeamRepository
            .GetSeveranceTeamByParamAsync(sevReportReqDTO);

        var data = _mapper.Map<IEnumerable<SeveranceByTeamDTO>>(sevTeam);
        return data;
    }

    public async Task<IEnumerable<SeveranceByTeamDTO>> MapSeveranceTeamByParamAsync(SeveranceByTeamFileRequestDTO sevByTeamReqDTO, string bankCode)
    {
        var sevTeam = await _unitOfWorkDp.SeveranceByTeamRepository
            .GetSeveranceTeamTotByParamAsync(new SeveranceRequestDTO
            {
                ServiceID = sevByTeamReqDTO.ServiceID,
                BranchID = sevByTeamReqDTO.BranchID,
                Ppayym = sevByTeamReqDTO.Ppayym.Replace("-", ""),
                PersonID = sevByTeamReqDTO.PersonID,
                Bank = bankCode,
            });

        var data = _mapper.Map<IEnumerable<SeveranceByTeamDTO>>(sevTeam);
        return data;
    }

    public async Task<XLWorkbook> SeveranceTeamExportExcelAsync(XLWorkbook workbook, SeveranceByTeamFileRequestDTO sevByTeamReqDTO, string bankName)
    {
        var worksheet = workbook.Worksheets.Add(bankName);
        var data = sevByTeamReqDTO.DocumentFiles;

        int currentRow = 2;
        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 1;

        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + Convert.ToDateTime(sevByTeamReqDTO.Ppayym).ToString("yyyy MMMM") +
                                                $"{Environment.NewLine + bankName}";
                                                
        worksheet.Cell(currentRow, 1).Value = "Dept";
        worksheet.Cell(currentRow, 2).Value = "Team";
        worksheet.Cell(currentRow, 3).Value = "Count";
        worksheet.Cell(currentRow, 4).Value = "Pesangon";
        worksheet.Cell(currentRow, 5).Value = "Peng. Masa Kerja";
        worksheet.Cell(currentRow, 6).Value = "Ganti Kerugian";
        worksheet.Cell(currentRow, 7).Value = "Cuti Tahunan";
        worksheet.Cell(currentRow, 8).Value = "Tunjangan Shift";
        worksheet.Cell(currentRow, 9).Value = "Insentif Lain2";
        worksheet.Cell(currentRow, 10).Value = "Premi Trans";
        worksheet.Cell(currentRow, 11).Value = "Severance";
        worksheet.Cell(currentRow, 12).Value = "Sisa Upah";
        worksheet.Cell(currentRow, 13).Value = "OT 150%";
        worksheet.Cell(currentRow, 14).Value = "OT 200%";
        worksheet.Cell(currentRow, 15).Value = "OT 300%";
        worksheet.Cell(currentRow, 16).Value = "OT 400%";
        worksheet.Cell(currentRow, 17).Value = "OT Total";
        worksheet.Cell(currentRow, 18).Value = "Early";
        worksheet.Cell(currentRow, 19).Value = "Pinj. Cuti";
        worksheet.Cell(currentRow, 20).Value = "Wages";
        worksheet.Cell(currentRow, 21).Value = "Total";
        worksheet.Cell(currentRow, 22).Value = "BPJS Kes";
        worksheet.Cell(currentRow, 23).Value = "BPJS JHT + JP";
        worksheet.Cell(currentRow, 24).Value = "PPh 21 Pesangon";
        worksheet.Cell(currentRow, 25).Value = "PPh 21 Gaji";
        worksheet.Cell(currentRow, 26).Value = "Netto";

        worksheet.Column(1).Width = 21.29;
        worksheet.Column(2).Width = 26.29;
        worksheet.Column(3).Width = 7;

        worksheet.Column(1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        worksheet.Range("A1:Z" + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:Z" + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:Z" + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:Z" + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:Z1").Merge();

        worksheet.Row(1).Height = 35.29;
        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Row(currentRow).Height = 40.29;

        for (int icol = 3; icol <= 26; icol++)
        {
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";

            if (icol > 3)
            {
                worksheet.Column(icol).Width = 11.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Column(icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }

        for (int x = 0; x < 26; x++)
        {
            worksheet.Cell(currentRow, x + 1).Style.Alignment.WrapText = true;
            worksheet.Cell(currentRow, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(currentRow, x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            worksheet.Cell(currentRow, x + 1).Style.Font.Bold = true;
            worksheet.Cell(currentRow, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        }

        var dataRow = currentRow + 1;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow, 1).Value = row.Dept_Name == "ZTotal" ? "Total" : row.Dept_Name;
            worksheet.Cell(dataRow, 2).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 3).Value = row.Cnt;
            worksheet.Cell(dataRow, 4).Value = row.Severance_Pay;
            worksheet.Cell(dataRow, 5).Value = row.Long_Service_Pay;
            worksheet.Cell(dataRow, 6).Value = row.Compen_For_Losses;
            worksheet.Cell(dataRow, 7).Value = row.Annual_Leave;
            worksheet.Cell(dataRow, 8).Value = row.Shift_Allow;
            worksheet.Cell(dataRow, 9).Value = row.Other_Incen;
            worksheet.Cell(dataRow, 10).Value = row.Trans_Allow;
            worksheet.Cell(dataRow, 11).Value = row.Severance_Total;
            worksheet.Cell(dataRow, 12).Value = row.Remaining_Wages;
            worksheet.Cell(dataRow, 13).Value = row.OT150_Amt;
            worksheet.Cell(dataRow, 14).Value = row.OT200_Amt;
            worksheet.Cell(dataRow, 15).Value = row.OT300_Amt;
            worksheet.Cell(dataRow, 16).Value = row.OT400_Amt;
            worksheet.Cell(dataRow, 17).Value = row.Overtime_Total;
            worksheet.Cell(dataRow, 18).Value = row.Early_Ded;
            worksheet.Cell(dataRow, 19).Value = row.Borr_Leave_Amt;
            worksheet.Cell(dataRow, 20).Value = row.Wages_Amt;
            worksheet.Cell(dataRow, 21).Value = row.Total;
            worksheet.Cell(dataRow, 22).Value = row.BPJS_Health;
            worksheet.Cell(dataRow, 23).Value = row.BPJS_JP;
            worksheet.Cell(dataRow, 24).Value = row.PPH21_Severance;
            worksheet.Cell(dataRow, 25).Value = row.PPH21_Salary;
            worksheet.Cell(dataRow, 26).Value = row.Netto;

            worksheet.Row(dataRow).Height = 19.29;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + dataRng + ":Z" + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":Z" + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":Z" + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }
}