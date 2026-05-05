using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister;
using HRReportServer.Business.Models.DTO.ReportData.Payroll.PayrollData.PayrollRegister.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.Payroll.PayrollData;

namespace HRReportServer.Services.Transactions.ReportData.Payroll.PayrollData;

public class PayrollRegisterService : IPayrollRegisterService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public PayrollRegisterService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<PayrollRegisterDTO>> GetPayrollRegisterByParamAsync(PayrollDataRequestDTO payDataReqDTO)
    {
        var payRegis = await _unitOfWorkDp.PayrollRegisterRepository
            .GetPayrollRegisterByParamAsync(payDataReqDTO);

        var data = _mapper.Map<IEnumerable<PayrollRegisterDTO>>(payRegis);
        return data;
    }

    public async Task<XLWorkbook> PayrollRegisterExportExcelAsync(XLWorkbook workbook, PayrollRegisterFileRequestDTO payRegisReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO",
                                         "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ", "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH",
                                         "BI", "BJ", "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR", "BS", "BT", "BU", "BV", "BW", "BX", "BY", "BZ", "CA",
                                         "CB", "CC", "CD", "CE", "CF", "CG", "CH", "CI", "CJ", "CK", "CL", "CM", "CN", "CO", "CP", "CQ", "CR", "CS", "CT" };

        var worksheet = workbook.Worksheets.Add("Payroll Register");
        var data = payRegisReqDTO.DocumentFiles;

        int xplus = 0;
        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        int dataCnt = data.Count() + 1;
        int dataRng = dataCnt + 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "Period";
        worksheet.Cell(currentRow, 2).Value = "Emp No";
        worksheet.Cell(currentRow, 3).Value = "Emp Name";
        worksheet.Cell(currentRow, 4).Value = "Dept Name";
        worksheet.Cell(currentRow, 5).Value = "Org Code";
        worksheet.Cell(currentRow, 6).Value = "Org Name";
        worksheet.Cell(currentRow, 7).Value = "Cost Center";
        worksheet.Cell(currentRow, 8).Value = "Cost Center Name";
        worksheet.Cell(currentRow, 9).Value = "Gender";
        worksheet.Cell(currentRow, 10).Value = "Job Position";
        worksheet.Cell(currentRow, 11).Value = "Job Name";
        worksheet.Cell(currentRow, 12).Value = "Emp Class";
        worksheet.Cell(currentRow, 13).Value = "Grp Hire Date";
        worksheet.Cell(currentRow, 14).Value = "Hire Date";
        worksheet.Cell(currentRow, 15).Value = "Retire Date";
        worksheet.Cell(currentRow, 16).Value = "HR Status";
        worksheet.Cell(currentRow, 17).Value = "Hire Type";
        worksheet.Cell(currentRow, 18).Value = "IE PPH Item";
        worksheet.Cell(currentRow, 19).Value = "Payroll Info";
        worksheet.Cell(currentRow + 1, 19).Value = "Pay Group";
        worksheet.Cell(currentRow + 1, 20).Value = "Salary Plan";
        worksheet.Cell(currentRow + 1, 21).Value = "Tax Status";
        worksheet.Cell(currentRow + 1, 22).Value = "National ID";
        worksheet.Cell(currentRow + 1, 23).Value = "Bank Name";
        worksheet.Cell(currentRow + 1, 24).Value = "Bank Account No.";
        worksheet.Cell(currentRow + 1, 25).Value = "Basic Salary";
        worksheet.Cell(currentRow, 26).Value = "Payroll Total";
        worksheet.Cell(currentRow + 1, 26).Value = "Gross Salary";
        worksheet.Cell(currentRow + 1, 27).Value = "Deduction Salary";
        worksheet.Cell(currentRow + 1, 28).Value = "Net Salary";
        worksheet.Cell(currentRow, 29).Value = "Allowance Info";
        worksheet.Cell(currentRow + 1, 29).Value = "Basic Salary";
        worksheet.Cell(currentRow + 1, 30).Value = "Position Allowance";
        worksheet.Cell(currentRow + 1, 31).Value = "Housing Allowance";
        worksheet.Cell(currentRow + 1, 32).Value = "Transport Allowance";
        worksheet.Cell(currentRow + 1, 33).Value = "Shift Allowance";
        worksheet.Cell(currentRow + 1, 34).Value = "OT 150%";
        worksheet.Cell(currentRow + 1, 35).Value = "OT 200%";
        worksheet.Cell(currentRow + 1, 36).Value = "OT 300%";
        worksheet.Cell(currentRow + 1, 37).Value = "OT 400%";
        worksheet.Cell(currentRow + 1, 38).Value = "Salary Adjustment";
        worksheet.Cell(currentRow + 1, 39).Value = "Business Trip Inc.";
        worksheet.Cell(currentRow + 1, 40).Value = "Diver Incentive";
        worksheet.Cell(currentRow + 1, 41).Value = "MSRT Incentive";
        worksheet.Cell(currentRow + 1, 42).Value = "Lebaran Incentive";
        worksheet.Cell(currentRow + 1, 43).Value = "Other Incentive";
        worksheet.Cell(currentRow + 1, 44).Value = "Meal Allowance";
        worksheet.Cell(currentRow + 1, 45).Value = "Absent Deduction";
        worksheet.Cell(currentRow + 1, 46).Value = "Prop. Deduction";
        worksheet.Cell(currentRow + 1, 47).Value = "Early Home Deduction";
        worksheet.Cell(currentRow + 1, 48).Value = "Sick Leave Deduction";
        worksheet.Cell(currentRow + 1, 49).Value = "Cost Saving Incentive";
        worksheet.Cell(currentRow, 50).Value = "BPJS Company Division";
        worksheet.Cell(currentRow + 1, 50).Value = "BPJS JP (Comp)";
        worksheet.Cell(currentRow + 1, 51).Value = "BPJS JHT (Comp)";
        worksheet.Cell(currentRow + 1, 52).Value = "BPJS Health (Comp)";
        worksheet.Cell(currentRow + 1, 53).Value = "BPJS JKM (Comp)";
        worksheet.Cell(currentRow + 1, 54).Value = "BPJS JKK (Comp)";
        worksheet.Cell(currentRow, 55).Value = "Deduction Info";
        worksheet.Cell(currentRow + 1, 55).Value = "Tax Income";
        worksheet.Cell(currentRow + 1, 56).Value = "BPJS JP (Emp)";
        worksheet.Cell(currentRow + 1, 57).Value = "BPJS JHT (Emp)";
        worksheet.Cell(currentRow + 1, 58).Value = "BPJS Health (Emp)";
        worksheet.Cell(currentRow + 1, 59).Value = "Union Deduction";
        worksheet.Cell(currentRow + 1, 60).Value = "Infaq Deduction";
        worksheet.Cell(currentRow + 1, 61).Value = "Mand Cooperative";
        worksheet.Cell(currentRow + 1, 62).Value = "Company Loan";
        worksheet.Cell(currentRow + 1, 63).Value = "DTP Allowance";
        worksheet.Cell(currentRow + 1, 64).Value = "Annual I/Tax Adjust";
        worksheet.Cell(currentRow, 65).Value = "Time & Labor Info";
        worksheet.Cell(currentRow + 1, 65).Value = "Job Days";
        worksheet.Cell(currentRow + 1, 66).Value = "Job Days (Act)";
        worksheet.Cell(currentRow + 1, 67).Value = "Holidays";
        worksheet.Cell(currentRow + 1, 68).Value = "Normal Shift Days";
        worksheet.Cell(currentRow + 1, 69).Value = "Shift-1 Days";
        worksheet.Cell(currentRow + 1, 70).Value = "Shift-2 Days";
        worksheet.Cell(currentRow + 1, 71).Value = "Shift-3 Days";
        worksheet.Cell(currentRow + 1, 72).Value = "Shift-2 Days (All)";
        worksheet.Cell(currentRow + 1, 73).Value = "Shift-3 Days (All)";
        worksheet.Cell(currentRow + 1, 74).Value = "Paid Abs Days";
        worksheet.Cell(currentRow + 1, 75).Value = "Unpaid Abs Days";
        worksheet.Cell(currentRow + 1, 76).Value = "Late - No Permit";
        worksheet.Cell(currentRow + 1, 77).Value = "Late - Permit Over 2h";
        worksheet.Cell(currentRow + 1, 78).Value = "Without Leave Days";
        worksheet.Cell(currentRow + 1, 79).Value = "Real Abs Days";
        worksheet.Cell(currentRow + 1, 80).Value = "Alternative Days";
        worksheet.Cell(currentRow + 1, 81).Value = "BIC Ded Days";
        worksheet.Cell(currentRow + 1, 82).Value = "ALW Ded Days";
        worksheet.Cell(currentRow + 1, 83).Value = "ATT Ded Days";
        worksheet.Cell(currentRow + 1, 84).Value = "Weekdays Out";
        worksheet.Cell(currentRow + 1, 85).Value = "Long Sick Seq";
        worksheet.Cell(currentRow + 1, 86).Value = "Legal Days";
        worksheet.Cell(currentRow + 1, 87).Value = "OT 150% Hrs";
        worksheet.Cell(currentRow + 1, 88).Value = "OT 200% Hrs";
        worksheet.Cell(currentRow + 1, 89).Value = "OT 200% Hol";
        worksheet.Cell(currentRow + 1, 90).Value = "OT 300% Hrs";
        worksheet.Cell(currentRow + 1, 91).Value = "OT 400% Hrs";
        worksheet.Cell(currentRow + 1, 92).Value = "OT Total Hrs";
        worksheet.Cell(currentRow + 1, 93).Value = "Late Hrs";
        worksheet.Cell(currentRow + 1, 94).Value = "Go-Out Hrs";
        worksheet.Cell(currentRow + 1, 95).Value = "Early Hrs";
        worksheet.Cell(currentRow + 1, 96).Value = "Annual Days";
        worksheet.Cell(currentRow + 1, 97).Value = "Man Hour";
        worksheet.Cell(currentRow, 98).Value = "DTP Flag";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 8.29;
        worksheet.Column(3).Width = 26.29;
        worksheet.Column(4).Width = 28.29;
        worksheet.Column(5).Width = 15.29;
        worksheet.Column(6).Width = 30.29;
        worksheet.Column(7).Width = 10.29;
        worksheet.Column(8).Width = 28.29;
        worksheet.Column(9).Width = 10.29;
        worksheet.Column(10).Width = 20.29;
        worksheet.Column(11).Width = 20.29;
        worksheet.Column(12).Width = 10.29;
        worksheet.Column(13).Width = 10.29;
        worksheet.Column(14).Width = 10.29;
        worksheet.Column(15).Width = 10.29;
        worksheet.Column(16).Width = 10.29;
        worksheet.Column(17).Width = 10.29;
        worksheet.Column(18).Width = 10.29;
        worksheet.Column(19).Width = 12.29;
        worksheet.Column(20).Width = 12.29;
        worksheet.Column(21).Width = 10.29;
        worksheet.Column(22).Width = 17.29;
        worksheet.Column(23).Width = 10.29;
        worksheet.Column(24).Width = 17.29;
        worksheet.Column(98).Width = 9.29;

        worksheet.Column(2).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(13).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(14).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(15).Style.DateFormat.Format = "yyyy-MM-dd";

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(14).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(15).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(16).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(17).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(21).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(98).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        worksheet.Row(1).Height = 20.29;
        worksheet.Row(2).Height = 35.29;

        for (int icol = 25; icol <= cellIdx; icol++)
        {
            worksheet.Column(icol).Style.NumberFormat.Format = "#,##0_);(#,##0);\"-\"";

            if (icol > 64)
            {
                worksheet.Column(icol).Width = 9.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
            else
            {
                worksheet.Column(icol).Width = 12.29;
                worksheet.Column(icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
        }

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "S" || ccnm == "Z" || ccnm == "AC" ||
                ccnm == "AX" || ccnm == "BC" || ccnm == "BM")
            {
                switch (ccnm)
                {
                    case "S":
                        xplus = 6;
                        break;
                    case "AC":
                        xplus = 19;
                        break;
                    case "AX":
                        xplus = 4;
                        break;
                    case "BC":
                        xplus = 9;
                        break;
                    case "BM":
                        xplus = 32;
                        break;
                    default:
                        xplus = 2;
                        break;
                }

                var ccnmr = cellNm[x + xplus];
                worksheet.Range(ccnm + "1:" + ccnmr + "1").Merge();
            }

            for (int z = 0; z < 2; z++)
            {
                worksheet.Cell(currentRow + z, x + 1).Style.Font.Bold = true;
                worksheet.Cell(currentRow + z, x + 1).Style.Alignment.WrapText = true;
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
            worksheet.Cell(dataRow, 1).Value = row.Payym == "Total" ? "Total" : String.Concat(row.Payym.Substring(0, 4), "-", row.Payym.Substring(4, 2));
            worksheet.Cell(dataRow, 2).Value = row.EmpNo;
            worksheet.Cell(dataRow, 3).Value = row.Name;
            worksheet.Cell(dataRow, 4).Value = row.Dept_Name;
            worksheet.Cell(dataRow, 5).Value = row.Org_Cd;
            worksheet.Cell(dataRow, 6).Value = row.Org_Nm;
            worksheet.Cell(dataRow, 7).Value = row.Costct;
            worksheet.Cell(dataRow, 8).Value = row.Costct_Nm;
            worksheet.Cell(dataRow, 9).Value = row.Gender;
            worksheet.Cell(dataRow, 10).Value = row.Job_Post_Nm;
            worksheet.Cell(dataRow, 11).Value = row.Job_Code_Nm;
            worksheet.Cell(dataRow, 12).Value = row.Emp_Type_Nm;
            worksheet.Cell(dataRow, 13).Value = row.GrpHireDate.ToString() == "0001/01/01 00:00:00" ? "" : row.GrpHireDate;
            worksheet.Cell(dataRow, 14).Value = row.HireDate.ToString() == "0001/01/01 00:00:00" ? "" : row.HireDate;
            worksheet.Cell(dataRow, 15).Value = row.RetireDate.ToString() == "0001/01/01 00:00:00" ? "" : row.RetireDate;
            worksheet.Cell(dataRow, 16).Value = row.Hr_Status_Nm;
            worksheet.Cell(dataRow, 17).Value = row.Hr_Type_Nm;
            worksheet.Cell(dataRow, 18).Value = row.IE_Pph_Flag;
            worksheet.Cell(dataRow, 19).Value = row.Pay_Grp_Nm;
            worksheet.Cell(dataRow, 20).Value = row.Sal_Plan_Nm;
            worksheet.Cell(dataRow, 21).Value = row.Tax_Status_Nm;
            worksheet.Cell(dataRow, 22).Value = row.NID;
            worksheet.Cell(dataRow, 23).Value = row.Bank_Nm;
            worksheet.Cell(dataRow, 24).Value = row.Bank_Acc_No;
            worksheet.Cell(dataRow, 25).Value = row.Base1_Amt;
            worksheet.Cell(dataRow, 26).Value = row.ErnTot_Amt;
            worksheet.Cell(dataRow, 27).Value = row.DedTot_Amt;
            worksheet.Cell(dataRow, 28).Value = row.Net_Amt;
            worksheet.Cell(dataRow, 29).Value = row.Basic_Sal;
            worksheet.Cell(dataRow, 30).Value = row.Tunj_Jab;
            worksheet.Cell(dataRow, 31).Value = row.House_Allow;
            worksheet.Cell(dataRow, 32).Value = row.Trans_Allow;
            worksheet.Cell(dataRow, 33).Value = row.Shift_Allow;
            worksheet.Cell(dataRow, 34).Value = row.OT150_Amt;
            worksheet.Cell(dataRow, 35).Value = row.OT200_Amt;
            worksheet.Cell(dataRow, 36).Value = row.OT300_Amt;
            worksheet.Cell(dataRow, 37).Value = row.OT400_Amt;
            worksheet.Cell(dataRow, 38).Value = row.Sal_Adj;
            worksheet.Cell(dataRow, 39).Value = row.Buss_Trip;
            worksheet.Cell(dataRow, 40).Value = row.Driver_Incen;
            worksheet.Cell(dataRow, 41).Value = row.Msrt_Incen;
            worksheet.Cell(dataRow, 42).Value = row.Lebaran_Incen;
            worksheet.Cell(dataRow, 43).Value = row.Other_Incen;
            worksheet.Cell(dataRow, 44).Value = row.Meal_Allow;
            worksheet.Cell(dataRow, 45).Value = row.Absn_Ded;
            worksheet.Cell(dataRow, 46).Value = row.Prop_Ded;
            worksheet.Cell(dataRow, 47).Value = row.Early_Ded;
            worksheet.Cell(dataRow, 48).Value = row.Sick_Ded;
            worksheet.Cell(dataRow, 49).Value = row.Cost_Save_Incen;
            worksheet.Cell(dataRow, 50).Value = row.BPJS_JP_Comp;
            worksheet.Cell(dataRow, 51).Value = row.BPJS_JHT_Comp;
            worksheet.Cell(dataRow, 52).Value = row.BPJS_Health_Comp;
            worksheet.Cell(dataRow, 53).Value = row.BPJS_JKM_Comp;
            worksheet.Cell(dataRow, 54).Value = row.BPJS_JKK_Comp;
            worksheet.Cell(dataRow, 55).Value = row.Tax_Incm;
            worksheet.Cell(dataRow, 56).Value = row.BPJS_JP_Emp;
            worksheet.Cell(dataRow, 57).Value = row.BPJS_JHT_Emp;
            worksheet.Cell(dataRow, 58).Value = row.BPJS_Health_Emp;
            worksheet.Cell(dataRow, 59).Value = row.Union_Ded;
            worksheet.Cell(dataRow, 60).Value = row.Infaq_Ded;
            worksheet.Cell(dataRow, 61).Value = row.Mand_Coop;
            worksheet.Cell(dataRow, 62).Value = row.Comp_Loan;
            worksheet.Cell(dataRow, 63).Value = row.Dtp_Allow;
            worksheet.Cell(dataRow, 64).Value = row.Ann_Tax_Adjust;
            worksheet.Cell(dataRow, 65).Value = row.Job_Days;
            worksheet.Cell(dataRow, 66).Value = row.Job_Days_Act;
            worksheet.Cell(dataRow, 67).Value = row.Holidays;
            worksheet.Cell(dataRow, 68).Value = row.Nor_Shift_Days;
            worksheet.Cell(dataRow, 69).Value = row.Shift1_Days;
            worksheet.Cell(dataRow, 70).Value = row.Shift2_Days;
            worksheet.Cell(dataRow, 71).Value = row.Shift3_Days;
            worksheet.Cell(dataRow, 72).Value = row.Shift2_Days_All;
            worksheet.Cell(dataRow, 73).Value = row.Shift3_Days_All;
            worksheet.Cell(dataRow, 74).Value = row.Paid_Abs_Days;
            worksheet.Cell(dataRow, 75).Value = row.Unpaid_Abs_Days;
            worksheet.Cell(dataRow, 76).Value = row.Late_No_Permit;
            worksheet.Cell(dataRow, 77).Value = row.Late_Permit_Over;
            worksheet.Cell(dataRow, 78).Value = row.Without_Leave_Days;
            worksheet.Cell(dataRow, 79).Value = row.Real_Abs_Days;
            worksheet.Cell(dataRow, 80).Value = row.Alternative_Days;
            worksheet.Cell(dataRow, 81).Value = row.Bic_Ded_Days;
            worksheet.Cell(dataRow, 82).Value = row.Alw_Ded_Days;
            worksheet.Cell(dataRow, 83).Value = row.Att_Ded_Days;
            worksheet.Cell(dataRow, 84).Value = row.Weekdays_Out;
            worksheet.Cell(dataRow, 85).Value = row.Long_Sick_Seq;
            worksheet.Cell(dataRow, 86).Value = row.Legal_Days;
            worksheet.Cell(dataRow, 87).Value = row.OT150_Hrs;
            worksheet.Cell(dataRow, 88).Value = row.OT200_Hrs;
            worksheet.Cell(dataRow, 89).Value = row.OT200_Hol;
            worksheet.Cell(dataRow, 90).Value = row.OT300_Hrs;
            worksheet.Cell(dataRow, 91).Value = row.OT400_Hrs;
            worksheet.Cell(dataRow, 92).Value = row.OTtot_Hrs;
            worksheet.Cell(dataRow, 93).Value = row.Late_Hrs;
            worksheet.Cell(dataRow, 94).Value = row.Go_Out_Hrs;
            worksheet.Cell(dataRow, 95).Value = row.Early_Hrs;
            worksheet.Cell(dataRow, 96).Value = row.Used_Annual_Days;
            worksheet.Cell(dataRow, 97).Value = row.Man_Hrs;
            worksheet.Cell(dataRow, 98).Value = row.Payym == "Total" ? "" : row.Dtp_Flag == 1 ? "Y" : "N";

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        /*** Total Summary ***/
        worksheet.Row(dataRng).Height = 20.29;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Font.Bold = true;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Fill.BackgroundColor = XLColor.FromArgb(223, 231, 222);

        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.BottomBorder = XLBorderStyleValues.Thick;
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.OutsideBorderColor = XLColor.FromArgb(156, 171, 153);
        worksheet.Range("A" + dataRng + ":" + cellNm[cellIdx] + dataRng).Style.Border.InsideBorderColor = XLColor.FromArgb(156, 171, 153);

        return workbook;
    }
}