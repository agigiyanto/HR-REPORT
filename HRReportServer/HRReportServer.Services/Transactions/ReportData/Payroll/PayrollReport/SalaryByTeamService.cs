using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Services.Transactions.ReportData.Payroll.PayrollReport;

public class SalaryByTeamService : ISalaryByTeamService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public SalaryByTeamService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SalaryByTeamDTO>> GetSalaryTeamByParamAsync(PayrollReportRequestDTO payReportReqDTO)
    {
        var salaryTeam = await _unitOfWorkDp.SalaryByTeamRepository
            .GetSalaryTeamByParamAsync(payReportReqDTO);

        var data = _mapper.Map<IEnumerable<SalaryByTeamDTO>>(salaryTeam);
        return data;
    }

    public async Task<IEnumerable<SalaryByTeamDTO>> MapSalaryTeamByParamAsync(SalaryByTeamFileRequestDTO salByTeamReqDTO, string bankCode)
    {
        var salaryTeam = await _unitOfWorkDp.SalaryByTeamRepository
            .GetSalaryTeamTotByParamAsync(new PayrollReportRequestDTO
            {
                ServiceID = salByTeamReqDTO.ServiceID,
                BranchID = salByTeamReqDTO.BranchID,
                Ppayym = salByTeamReqDTO.Ppayym.Replace("-", ""),
                PayType = salByTeamReqDTO.PayType,
                Bank = bankCode,
            });

        var data = _mapper.Map<IEnumerable<SalaryByTeamDTO>>(salaryTeam);
        return data;
    }

    public async Task<XLWorkbook> SalaryTeamExportExcelAsync(XLWorkbook workbook, SalaryByTeamFileRequestDTO salByTeamReqDTO, string bankName)
    {
        var worksheet = workbook.Worksheets.Add(bankName);
        var data = salByTeamReqDTO.DocumentFiles;

        int currentRow = 2;
        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 1;

        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + Convert.ToDateTime(salByTeamReqDTO.Ppayym).ToString("yyyy MMMM") +
                                                $"{Environment.NewLine + bankName}";
                                                
        worksheet.Cell(currentRow, 1).Value = "Dept";
        worksheet.Cell(currentRow, 2).Value = "Team";
        worksheet.Cell(currentRow, 3).Value = "Count";
        worksheet.Cell(currentRow, 4).Value = "Gross Salary";
        worksheet.Cell(currentRow, 5).Value = "Deduction Salary";
        worksheet.Cell(currentRow, 6).Value = "Net Salary";
        worksheet.Cell(currentRow, 7).Value = "Basic Salary";
        worksheet.Cell(currentRow, 8).Value = "Position Allowance";
        worksheet.Cell(currentRow, 9).Value = "Housing Allowance";
        worksheet.Cell(currentRow, 10).Value = "Transport Allowance";
        worksheet.Cell(currentRow, 11).Value = "Shift Allowance";
        worksheet.Cell(currentRow, 12).Value = "OT 150%";
        worksheet.Cell(currentRow, 13).Value = "OT 200%";
        worksheet.Cell(currentRow, 14).Value = "OT 300%";
        worksheet.Cell(currentRow, 15).Value = "OT 400%";
        worksheet.Cell(currentRow, 16).Value = "Salary Adjustment";
        worksheet.Cell(currentRow, 17).Value = "Business Trip Incentive";
        worksheet.Cell(currentRow, 18).Value = "Driver Incentive";
        worksheet.Cell(currentRow, 19).Value = "MSRT";
        worksheet.Cell(currentRow, 20).Value = "Lebaran Incentive";
        worksheet.Cell(currentRow, 21).Value = "Other Incentive";
        worksheet.Cell(currentRow, 22).Value = "Meal Allowance";
        worksheet.Cell(currentRow, 23).Value = "Absenteeism and Sick Leave Deduction";
        worksheet.Cell(currentRow, 24).Value = "Proportional Deduction";
        worksheet.Cell(currentRow, 25).Value = "Early Home Deduction";
        worksheet.Cell(currentRow, 26).Value = "Sick Leave Deduction";
        worksheet.Cell(currentRow, 27).Value = "BPJS JP (Comp)";
        worksheet.Cell(currentRow, 28).Value = "BPJS JHT (Comp)";
        worksheet.Cell(currentRow, 29).Value = "BPJS Health (Comp)";
        worksheet.Cell(currentRow, 30).Value = "BPJS JKM (Comp)";
        worksheet.Cell(currentRow, 31).Value = "BPJS JKK (Comp)";
        worksheet.Cell(currentRow, 32).Value = "Tax Income";
        worksheet.Cell(currentRow, 33).Value = "BPJS JP (Emp)";
        worksheet.Cell(currentRow, 34).Value = "BPJS JHT (Emp)";
        worksheet.Cell(currentRow, 35).Value = "BPJS Health (Emp)";
        worksheet.Cell(currentRow, 36).Value = "Union Deduction";
        worksheet.Cell(currentRow, 37).Value = "Infaq Deduction";
        worksheet.Cell(currentRow, 38).Value = "Mandatory Cooperative Deduction";
        worksheet.Cell(currentRow, 39).Value = "Company Loan Deduction";
        worksheet.Cell(currentRow, 40).Value = "DTP Allowance";

        worksheet.Column(1).Width = 21.29;
        worksheet.Column(2).Width = 26.29;
        worksheet.Column(3).Width = 7;

        worksheet.Column(1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        worksheet.Range("A1:AN" + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:AN" + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:AN" + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:AN" + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:AN1").Merge();

        worksheet.Row(1).Height = 35.29;
        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Row(currentRow).Height = 40.29;

        for (int icol = 3; icol <= 40; icol++)
        {
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";

            if (icol > 3)
            {
                worksheet.Column(icol).Width = 11.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Column(icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }

        for (int x = 0; x < 40; x++)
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
            worksheet.Cell(dataRow, 1).Value = row.Dept_Name == "ZTotal" ? "Total" :
                                               row.Dept_Name == "Z1Grand Total" ? "Grand Total" : row.Dept_Name;
            worksheet.Cell(dataRow, 2).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 3).Value = row.Cnt;
            worksheet.Cell(dataRow, 4).Value = row.ErnTot_Amt;
            worksheet.Cell(dataRow, 5).Value = row.DedTot_Amt;
            worksheet.Cell(dataRow, 6).Value = row.Net_Amt;
            worksheet.Cell(dataRow, 7).Value = row.Basic_Sal;
            worksheet.Cell(dataRow, 8).Value = row.Tunj_Jab;
            worksheet.Cell(dataRow, 9).Value = row.House_Allow;
            worksheet.Cell(dataRow, 10).Value = row.Trans_Allow;
            worksheet.Cell(dataRow, 11).Value = row.Shift_Allow;
            worksheet.Cell(dataRow, 12).Value = row.OT150_Amt;
            worksheet.Cell(dataRow, 13).Value = row.OT200_Amt;
            worksheet.Cell(dataRow, 14).Value = row.OT300_Amt;
            worksheet.Cell(dataRow, 15).Value = row.OT400_Amt;           
            worksheet.Cell(dataRow, 16).Value = row.Sal_Adj;
            worksheet.Cell(dataRow, 17).Value = row.Buss_Trip;
            worksheet.Cell(dataRow, 18).Value = row.Driver_Incen;
            worksheet.Cell(dataRow, 19).Value = row.Msrt_Incen;
            worksheet.Cell(dataRow, 20).Value = row.Lebaran_Incen;
            worksheet.Cell(dataRow, 21).Value = row.Other_Incen;
            worksheet.Cell(dataRow, 22).Value = row.Meal_Allow;
            worksheet.Cell(dataRow, 23).Value = row.Absn_Ded;
            worksheet.Cell(dataRow, 24).Value = row.Prop_Ded;    
            worksheet.Cell(dataRow, 25).Value = row.Early_Ded;
            worksheet.Cell(dataRow, 26).Value = row.Sick_Ded;
            worksheet.Cell(dataRow, 27).Value = row.BPJS_JP_Comp;
            worksheet.Cell(dataRow, 28).Value = row.BPJS_JHT_Comp;
            worksheet.Cell(dataRow, 29).Value = row.BPJS_Health_Comp;
            worksheet.Cell(dataRow, 30).Value = row.BPJS_JKM_Comp;
            worksheet.Cell(dataRow, 31).Value = row.BPJS_JKK_Comp;     
            worksheet.Cell(dataRow, 32).Value = row.Tax_Incm;
            worksheet.Cell(dataRow, 33).Value = row.BPJS_JP_Emp;
            worksheet.Cell(dataRow, 34).Value = row.BPJS_JHT_Emp;
            worksheet.Cell(dataRow, 35).Value = row.BPJS_Health_Emp;
            worksheet.Cell(dataRow, 36).Value = row.Union_Ded;
            worksheet.Cell(dataRow, 37).Value = row.Infaq_Ded;
            worksheet.Cell(dataRow, 38).Value = row.Mand_Coop;
            worksheet.Cell(dataRow, 39).Value = row.Comp_Loan;
            worksheet.Cell(dataRow, 40).Value = row.Dtp_Allow;
            
            if (row.Dept_Name == "ZTotal")
            {
                worksheet.Range("A" + dataRow + ":AN" + dataRow).Style.Font.Bold = true;
                worksheet.Range("A" + dataRow + ":AN" + dataRow).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
                worksheet.Range("A" + dataRow + ":AN" + dataRow).Style.Border.BottomBorder = XLBorderStyleValues.Dotted;
            }

            worksheet.Row(dataRow).Height = 19.29;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + dataRng + ":AN" + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":AN" + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":AN" + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }
    

    /*public async Task<XLWorkbook> SalaryTeamExportExcelAsync(XLWorkbook workbook, SalaryByTeamFileRequestDTO salByTeamReqDTO, string bankName)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
                                         "U" };

        var currentRow = 2;
        var worksheet = workbook.Worksheets.Add(bankName);
        var data = salByTeamReqDTO.DocumentFiles;

        int dataCnt = data.Count() + 1;
        int dataRng = ((dataCnt * 2) + 1);

        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + Convert.ToDateTime(salByTeamReqDTO.Ppayym).ToString("yyyy MMMM") +
            $"{Environment.NewLine + bankName}";
        worksheet.Cell(currentRow, 1).Value = "Dept";
        worksheet.Cell(currentRow, 2).Value = "Team";
        worksheet.Cell(currentRow, 3).Value = "Count";
        worksheet.Cell(currentRow, 4).Value = "Basic Salary";
        worksheet.Cell(currentRow + 1, 4).Value = "Position Allowance";
        worksheet.Cell(currentRow, 5).Value = "OT 150%";
        worksheet.Cell(currentRow + 1, 5).Value = "OT 200%";
        worksheet.Cell(currentRow, 6).Value = "OT 300%";
        worksheet.Cell(currentRow + 1, 6).Value = "OT 400%";
        worksheet.Cell(currentRow, 7).Value = "OT Total";
        worksheet.Cell(currentRow, 8).Value = "Housing Allowance";
        worksheet.Cell(currentRow + 1, 8).Value = "Transport Allowance";
        worksheet.Cell(currentRow, 9).Value = "Shift Allowance";
        worksheet.Cell(currentRow + 1, 9).Value = "Salary Adjustment";
        worksheet.Cell(currentRow, 10).Value = "Business Trip Incentive";
        worksheet.Cell(currentRow + 1, 10).Value = "Driver Incentive";
        worksheet.Cell(currentRow, 11).Value = "Other Incentive";
        worksheet.Cell(currentRow + 1, 11).Value = "";
        worksheet.Cell(currentRow, 12).Value = "Proportional Deduction";
        worksheet.Cell(currentRow + 1, 12).Value = "Absenteeism and Sick Leave Deduction";
        worksheet.Cell(currentRow, 13).Value = "Early Home Deduction";
        worksheet.Cell(currentRow + 1, 13).Value = "Sick Leave Deduction";
        worksheet.Cell(currentRow, 14).Value = "MSRT";
        worksheet.Cell(currentRow + 1, 14).Value = "Meal Allowance";
        worksheet.Cell(currentRow, 15).Value = "Gross Salary";
        worksheet.Cell(currentRow, 16).Value = "Tax Income";
        worksheet.Cell(currentRow + 1, 16).Value = "BPJS JP (Emp)";
        worksheet.Cell(currentRow, 17).Value = "BPJS JHT (Emp)";
        worksheet.Cell(currentRow + 1, 17).Value = "BPJS Health (Emp)";
        worksheet.Cell(currentRow, 18).Value = "Union Deduction";
        worksheet.Cell(currentRow + 1, 18).Value = "Mandatory Cooperative Deduction";
        worksheet.Cell(currentRow, 19).Value = "Company Loan Deduction";
        worksheet.Cell(currentRow + 1, 19).Value = "Infaq Deduction";
        worksheet.Cell(currentRow, 20).Value = "DTP Allowance";
        worksheet.Cell(currentRow + 1, 20).Value = "Deduction Salary";
        worksheet.Cell(currentRow, 21).Value = "Net Salary";

        worksheet.Column(1).Width = 21.29;
        worksheet.Column(2).Width = 24.29;
        worksheet.Column(3).Width = 7;

        worksheet.Column(1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        worksheet.Range("A1:U" + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:U" + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:U" + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:U" + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:U1").Merge();
        
        worksheet.Row(1).Height = 35.29;
        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 3; icol <= 21; icol++)
        {
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";

            if (icol > 3)
            {
                worksheet.Column(icol).Width = 11.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Column(icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }

        for (int x = 0; x < 21; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(3, x + 1).Value.IsBlank) worksheet.Range(ccnm + "2:" + ccnm + "3").Merge();

            for (int z = 0; z < 2; z++)
            {
                worksheet.Row(currentRow + z).Height = 40.29;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.WrapText = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
            }
        }

        var spcCol = 0;
        var dataRow = currentRow + 2;
        foreach (var row in data)
        {
            worksheet.Cell(dataRow + spcCol, 1).Value = row.Dept_Name == "ZTotal" ? "Total" : row.Dept_Name;
            worksheet.Cell(dataRow + spcCol, 2).Value = row.Org_Nm;
            worksheet.Cell(dataRow + spcCol, 3).Value = row.Cnt;
            worksheet.Cell(dataRow + spcCol, 4).Value = row.Basic_Sal;
            worksheet.Cell(dataRow + (spcCol + 1), 4).Value = row.Tunj_Jab;
            worksheet.Cell(dataRow + spcCol, 5).Value = row.OT150_Amt;
            worksheet.Cell(dataRow + (spcCol + 1), 5).Value = row.OT200_Amt;
            worksheet.Cell(dataRow + spcCol, 6).Value = row.OT300_Amt;
            worksheet.Cell(dataRow + (spcCol + 1), 6).Value = row.OT400_Amt;
            worksheet.Cell(dataRow + spcCol, 7).Value = (row.OT150_Amt + row.OT200_Amt + row.OT300_Amt + row.OT400_Amt);
            worksheet.Cell(dataRow + spcCol, 8).Value = row.House_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 8).Value = row.Trans_Allow;
            worksheet.Cell(dataRow + spcCol, 9).Value = row.Shift_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 9).Value = row.Sal_Adj;
            worksheet.Cell(dataRow + spcCol, 10).Value = row.Buss_Trip;
            worksheet.Cell(dataRow + (spcCol + 1), 10).Value = row.Driver_Incen;
            worksheet.Cell(dataRow + spcCol, 11).Value = row.Other_Incen;
            worksheet.Cell(dataRow + (spcCol + 1), 11).Value = 0;
            worksheet.Cell(dataRow + spcCol, 12).Value = row.Prop_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 12).Value = row.Absn_Ded;
            worksheet.Cell(dataRow + spcCol, 13).Value = row.Early_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 13).Value = row.Sick_Ded;
            worksheet.Cell(dataRow + spcCol, 14).Value = row.Msrt_Incen;
            worksheet.Cell(dataRow + (spcCol + 1), 14).Value = row.Meal_Allow;
            worksheet.Cell(dataRow + spcCol, 15).Value = row.ErnTot_Amt;
            worksheet.Cell(dataRow + spcCol, 16).Value = row.Tax_Incm;
            worksheet.Cell(dataRow + (spcCol + 1), 16).Value = row.BPJS_JP_Emp;
            worksheet.Cell(dataRow + spcCol, 17).Value = row.BPJS_JHT_Emp;
            worksheet.Cell(dataRow + (spcCol + 1), 17).Value = row.BPJS_Health_Emp;
            worksheet.Cell(dataRow + spcCol, 18).Value = row.Union_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 18).Value = row.Mand_Coop;
            worksheet.Cell(dataRow + spcCol, 19).Value = row.Comp_Loan;
            worksheet.Cell(dataRow + (spcCol + 1), 19).Value = row.Infaq_Ded;
            worksheet.Cell(dataRow + spcCol, 20).Value = row.Dtp_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 20).Value = row.DedTot_Amt;
            worksheet.Cell(dataRow + spcCol, 21).Value = row.Net_Amt;

            worksheet.Row(dataRow + spcCol).Height = 19.29;
            worksheet.Row(dataRow + (spcCol + 1)).Height = 19.29;
            worksheet.Range("A" + (dataRow + spcCol) + ":" + "A" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("B" + (dataRow + spcCol) + ":" + "B" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("C" + (dataRow + spcCol) + ":" + "C" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("G" + (dataRow + spcCol) + ":" + "G" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("O" + (dataRow + spcCol) + ":" + "O" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("U" + (dataRow + spcCol) + ":" + "U" + (dataRow + (spcCol + 1))).Merge();

            spcCol += 1;
            dataRow += 1;
        }

        /*** Total Summary ***/
        /*worksheet.Range("A" + (dataRng - 1) + ":U" + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + (dataRng - 1) + ":U" + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":U" + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }*/
}