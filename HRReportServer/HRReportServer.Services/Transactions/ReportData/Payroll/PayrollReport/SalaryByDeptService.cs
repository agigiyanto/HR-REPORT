using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollReport.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollReport;

namespace HRReportServer.Services.Transactions.ReportData.Payroll.PayrollReport;

public class SalaryByDeptService : ISalaryByDeptService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public SalaryByDeptService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SalaryByDeptDTO>> GetSalaryDeptByParamAsync(PayrollReportRequestDTO payReportReqDTO)
    {
        var salaryDept = await _unitOfWorkDp.SalaryByDeptRepository
            .GetSalaryDeptByParamAsync(payReportReqDTO);

        var data = _mapper.Map<IEnumerable<SalaryByDeptDTO>>(salaryDept);
        return data;
    }

    public async Task<IEnumerable<SalaryByDeptDTO>> MapSalaryDeptByParamAsync(SalaryByDeptFileRequestDTO salByDeptReqDTO, string bankCode)
    {
        var salaryDept = await _unitOfWorkDp.SalaryByDeptRepository
            .GetSalaryDeptTotByParamAsync(new PayrollReportRequestDTO
            {
                ServiceID = salByDeptReqDTO.ServiceID,
                BranchID = salByDeptReqDTO.BranchID,
                Ppayym = salByDeptReqDTO.Ppayym.Replace("-", ""),
                PayType = salByDeptReqDTO.PayType,
                Bank = bankCode,
            });

        var data = _mapper.Map<IEnumerable<SalaryByDeptDTO>>(salaryDept);
        return data;
    }

    public async Task<XLWorkbook> SalaryDeptExportExcelAsync(XLWorkbook workbook, SalaryByDeptFileRequestDTO salByDeptReqDTO, string bankName)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T" };

        var worksheet = workbook.Worksheets.Add(bankName);
        var data = salByDeptReqDTO.DocumentFiles;

        int currentRow = 2;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = ((dataCnt * 2) + 1);

        worksheet.Style.Font.FontSize = 8.5;
        worksheet.Cell(1, 1).Value = "Period : " + Convert.ToDateTime(salByDeptReqDTO.Ppayym).ToString("yyyy MMMM") +
                                                $"{Environment.NewLine + bankName}";
                                                
        worksheet.Cell(currentRow, 1).Value = "Dept";
        worksheet.Cell(currentRow, 2).Value = "Count";
        worksheet.Cell(currentRow, 3).Value = "Basic Salary";
        worksheet.Cell(currentRow + 1, 3).Value = "Position Allowance";
        worksheet.Cell(currentRow, 4).Value = "OT 150%";
        worksheet.Cell(currentRow + 1, 4).Value = "OT 200%";
        worksheet.Cell(currentRow, 5).Value = "OT 300%";
        worksheet.Cell(currentRow + 1, 5).Value = "OT 400%";
        worksheet.Cell(currentRow, 6).Value = "OT Total";
        worksheet.Cell(currentRow, 7).Value = "Housing Allowance";
        worksheet.Cell(currentRow + 1, 7).Value = "Transport Allowance";
        worksheet.Cell(currentRow, 8).Value = "Shift Allowance";
        worksheet.Cell(currentRow + 1, 8).Value = "Salary Adjustment";
        worksheet.Cell(currentRow, 9).Value = "Business Trip Incentive";
        worksheet.Cell(currentRow + 1, 9).Value = "Driver Incentive";
        worksheet.Cell(currentRow, 10).Value = "Other Incentive";
        worksheet.Cell(currentRow + 1, 10).Value = "Lebaran Incentive";
        worksheet.Cell(currentRow, 11).Value = "Proportional Deduction";
        worksheet.Cell(currentRow + 1, 11).Value = "Absenteeism and Sick Leave Deduction";
        worksheet.Cell(currentRow, 12).Value = "Early Home Deduction";
        worksheet.Cell(currentRow + 1, 12).Value = "Sick Leave Deduction";
        worksheet.Cell(currentRow, 13).Value = "MSRT";
        worksheet.Cell(currentRow + 1, 13).Value = "Meal Allowance";
        worksheet.Cell(currentRow, 14).Value = "Gross Salary";
        worksheet.Cell(currentRow, 15).Value = "Tax Income";
        worksheet.Cell(currentRow + 1, 15).Value = "BPJS JP (Emp)";
        worksheet.Cell(currentRow, 16).Value = "BPJS JHT (Emp)";
        worksheet.Cell(currentRow + 1, 16).Value = "BPJS Health (Emp)";
        worksheet.Cell(currentRow, 17).Value = "Union Deduction";
        worksheet.Cell(currentRow + 1, 17).Value = "Mandatory Cooperative Deduction";
        worksheet.Cell(currentRow, 18).Value = "Company Loan Deduction";
        worksheet.Cell(currentRow + 1, 18).Value = "Infaq Deduction";
        worksheet.Cell(currentRow, 19).Value = "DTP Allowance";
        worksheet.Cell(currentRow + 1, 19).Value = "Deduction Salary";
        worksheet.Cell(currentRow, 20).Value = "Net Salary";

        worksheet.Column(1).Width = 21.29;
        worksheet.Column(2).Width = 7;

        worksheet.Column(1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A1:" + cellNm[cellIdx] + "1").Merge();
        
        worksheet.Row(1).Height = 35.29;
        worksheet.Row(1).Style.Font.Bold = true;
        worksheet.Row(1).Style.Font.FontSize = 9;
        worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int icol = 2; icol <= 20; icol++)
        {
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";

            if (icol > 2)
            {
                worksheet.Column(icol).Width = 11.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                worksheet.Column(icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
        }

        for (int x = 0; x < 20; x++)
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
            worksheet.Cell(dataRow + spcCol, 2).Value = row.Cnt;
            worksheet.Cell(dataRow + spcCol, 3).Value = row.Basic_Sal;
            worksheet.Cell(dataRow + (spcCol + 1), 3).Value = row.Tunj_Jab;
            worksheet.Cell(dataRow + spcCol, 4).Value = row.OT150_Amt;
            worksheet.Cell(dataRow + (spcCol + 1), 4).Value = row.OT200_Amt;
            worksheet.Cell(dataRow + spcCol, 5).Value = row.OT300_Amt;
            worksheet.Cell(dataRow + (spcCol + 1), 5).Value = row.OT400_Amt;
            worksheet.Cell(dataRow + spcCol, 6).Value = (row.OT150_Amt + row.OT200_Amt + row.OT300_Amt + row.OT400_Amt);
            worksheet.Cell(dataRow + spcCol, 7).Value = row.House_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 7).Value = row.Trans_Allow;
            worksheet.Cell(dataRow + spcCol, 8).Value = row.Shift_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 8).Value = row.Sal_Adj;
            worksheet.Cell(dataRow + spcCol, 9).Value = row.Buss_Trip;
            worksheet.Cell(dataRow + (spcCol + 1), 9).Value = row.Driver_Incen;
            worksheet.Cell(dataRow + spcCol, 10).Value = row.Other_Incen;
            worksheet.Cell(dataRow + (spcCol + 1), 10).Value = row.Lebaran_Incen;
            worksheet.Cell(dataRow + spcCol, 11).Value = row.Prop_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 11).Value = row.Absn_Ded;
            worksheet.Cell(dataRow + spcCol, 12).Value = row.Early_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 12).Value = row.Sick_Ded;
            worksheet.Cell(dataRow + spcCol, 13).Value = row.Msrt_Incen;
            worksheet.Cell(dataRow + (spcCol + 1), 13).Value = row.Meal_Allow;
            worksheet.Cell(dataRow + spcCol, 14).Value = row.ErnTot_Amt;
            worksheet.Cell(dataRow + spcCol, 15).Value = row.Tax_Incm;
            worksheet.Cell(dataRow + (spcCol + 1), 15).Value = row.BPJS_JP_Emp;
            worksheet.Cell(dataRow + spcCol, 16).Value = row.BPJS_JHT_Emp;
            worksheet.Cell(dataRow + (spcCol + 1), 16).Value = row.BPJS_Health_Emp;
            worksheet.Cell(dataRow + spcCol, 17).Value = row.Union_Ded;
            worksheet.Cell(dataRow + (spcCol + 1), 17).Value = row.Mand_Coop;
            worksheet.Cell(dataRow + spcCol, 18).Value = row.Comp_Loan;
            worksheet.Cell(dataRow + (spcCol + 1), 18).Value = row.Infaq_Ded;
            worksheet.Cell(dataRow + spcCol, 19).Value = row.Dtp_Allow;
            worksheet.Cell(dataRow + (spcCol + 1), 19).Value = row.DedTot_Amt;
            worksheet.Cell(dataRow + spcCol, 20).Value = row.Net_Amt;

            worksheet.Row(dataRow + spcCol).Height = 19.29;
            worksheet.Row(dataRow + (spcCol + 1)).Height = 19.29;
            worksheet.Range("A" + (dataRow + spcCol) + ":" + "A" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("B" + (dataRow + spcCol) + ":" + "B" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("F" + (dataRow + spcCol) + ":" + "F" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("N" + (dataRow + spcCol) + ":" + "N" + (dataRow + (spcCol + 1))).Merge();
            worksheet.Range("T" + (dataRow + spcCol) + ":" + "T" + (dataRow + (spcCol + 1))).Merge();

            spcCol += 1;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Range("A" + (dataRng - 1) + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + (dataRng - 1) + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;

        return workbook;
    }
}