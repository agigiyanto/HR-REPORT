using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;
using HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.WorkfAdmin.HRInfo;

namespace HRReportServer.Services.Transactions.ReportData.WorkfAdmin.HRInfo;

public class PersonalSearchService : IPersonalSearchService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public PersonalSearchService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<PersonalDataDTO>> GetPersonalDataByParamAsync(PersonalDataRequestDTO personalReqDTO)
    {
        var personalData = await _unitOfWorkDp.PersonalSearchRepository
            .GetPersonalDataByParamAsync(personalReqDTO);

        var data = _mapper.Map<IEnumerable<PersonalDataDTO>>(personalData);
        return data;
    }

    public async Task<IEnumerable<PersonalDataPhtDTO>> GetPersonalDataPhtByParamAsync(PersonalDataPhtRequestDTO personalReqDTO)
    {
        var personalDataPht = await _unitOfWorkDp.PersonalSearchRepository
            .GetPersonalDataPhtByParamAsync(personalReqDTO);

        var data = _mapper.Map<IEnumerable<PersonalDataPhtDTO>>(personalDataPht);
        return data;
    }

    public async Task<IEnumerable<PersonalSearchDTO>> GetPersonalSearchByParamAsync(PersonalSearchRequestDTO personalReqDTO)
    {
        var personalSearch = await _unitOfWorkDp.PersonalSearchRepository
            .GetPersonalSearchByParamAsync(personalReqDTO);

        var data = _mapper.Map<IEnumerable<PersonalSearchDTO>>(personalSearch);
        return data;
    }

    public async Task<XLWorkbook> PersonalSearchExportExcelAsync(XLWorkbook workbook, PersonalSearchFileRequestDTO personalReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V",
                                         "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO",
                                         "AP", "AQ", "AR" };

        var worksheet = workbook.Worksheets.Add("Personal Search");
        var data = personalReqDTO.DocumentFiles;

        int xplus = 0;
        int currentRow = 1;
        int cellIdx = cellNm.Length - 1;

        worksheet.RowHeight = 15;
        worksheet.Style.Font.FontSize = 8.5;

        worksheet.Cell(currentRow, 1).Value = "Emp No";
        worksheet.Cell(currentRow, 2).Value = "Emp Name";
        worksheet.Cell(currentRow, 3).Value = "Dept Name";
        worksheet.Cell(currentRow, 4).Value = "Org Code";
        worksheet.Cell(currentRow, 5).Value = "Org Name";
        worksheet.Cell(currentRow, 6).Value = "Gender";
        worksheet.Cell(currentRow, 7).Value = "Job Position";
        worksheet.Cell(currentRow, 8).Value = "Service Info";
        worksheet.Cell(currentRow + 1, 8).Value = "Emp Status";
        worksheet.Cell(currentRow + 1, 9).Value = "Hire Date";
        worksheet.Cell(currentRow + 1, 10).Value = "Retire Date";
        worksheet.Cell(currentRow + 1, 11).Value = "Working Period";
        worksheet.Cell(currentRow, 12).Value = "Age Info";
        worksheet.Cell(currentRow + 1, 12).Value = "Birth Place";
        worksheet.Cell(currentRow + 1, 13).Value = "Birth Date";
        worksheet.Cell(currentRow + 1, 14).Value = "Age";
        worksheet.Cell(currentRow, 15).Value = "Social INS / Pass No";
        worksheet.Cell(currentRow + 1, 15).Value = "Family Card";
        worksheet.Cell(currentRow + 1, 16).Value = "National ID";
        worksheet.Cell(currentRow, 17).Value = "Contact Info";
        worksheet.Cell(currentRow + 1, 17).Value = "Phone";
        worksheet.Cell(currentRow + 1, 18).Value = "Address";
        worksheet.Cell(currentRow + 1, 19).Value = "RT";
        worksheet.Cell(currentRow + 1, 20).Value = "RW";
        worksheet.Cell(currentRow + 1, 21).Value = "Village";
        worksheet.Cell(currentRow + 1, 22).Value = "District";
        worksheet.Cell(currentRow + 1, 23).Value = "Region";
        worksheet.Cell(currentRow + 1, 24).Value = "Province";
        worksheet.Cell(currentRow + 1, 25).Value = "Postal Code";
        worksheet.Cell(currentRow + 1, 26).Value = "Email";
        worksheet.Cell(currentRow + 1, 27).Value = "Full Address";
        worksheet.Cell(currentRow, 28).Value = "Payroll Info";
        worksheet.Cell(currentRow + 1, 28).Value = "Pay Class";
        worksheet.Cell(currentRow + 1, 29).Value = "Tax Status";
        worksheet.Cell(currentRow + 1, 30).Value = "NPWP No.";
        worksheet.Cell(currentRow + 1, 31).Value = "BPJS Kes No.";
        worksheet.Cell(currentRow + 1, 32).Value = "BPJS TK No.";
        worksheet.Cell(currentRow, 33).Value = "Bank Info";
        worksheet.Cell(currentRow + 1, 33).Value = "Bank Name";
        worksheet.Cell(currentRow + 1, 34).Value = "Bank Account No.";
        worksheet.Cell(currentRow + 1, 35).Value = "Bank Account Name";
        worksheet.Cell(currentRow, 36).Value = "Union";
        worksheet.Cell(currentRow, 37).Value = "Martial Status";
        worksheet.Cell(currentRow, 38).Value = "Religion";
        worksheet.Cell(currentRow, 39).Value = "Last Education";
        worksheet.Cell(currentRow, 40).Value = "Labor STO";
        worksheet.Cell(currentRow, 41).Value = "Mother";
        worksheet.Cell(currentRow, 42).Value = "Retire Classification";
        worksheet.Cell(currentRow, 43).Value = "Cost Center";
        worksheet.Cell(currentRow, 44).Value = "Cost Center Name";

        worksheet.Column(1).Width = 8.29;
        worksheet.Column(2).Width = 26.29;
        worksheet.Column(3).Width = 28.29;
        worksheet.Column(4).Width = 15.29;
        worksheet.Column(5).Width = 30.29;
        worksheet.Column(6).Width = 10.29;
        worksheet.Column(7).Width = 20.29;
        worksheet.Column(8).Width = 10.29;
        worksheet.Column(9).Width = 10.29;
        worksheet.Column(10).Width = 10.29;
        worksheet.Column(11).Width = 14.29;
        worksheet.Column(12).Width = 15.29;
        worksheet.Column(13).Width = 10.29;
        worksheet.Column(14).Width = 8.29;
        worksheet.Column(15).Width = 17.29;
        worksheet.Column(16).Width = 17.29;
        worksheet.Column(17).Width = 13.29;
        worksheet.Column(18).Width = 40.29;
        worksheet.Column(19).Width = 8.29;
        worksheet.Column(20).Width = 8.29;
        worksheet.Column(21).Width = 20.29;
        worksheet.Column(22).Width = 20.29;
        worksheet.Column(23).Width = 20.29;
        worksheet.Column(24).Width = 20.29;
        worksheet.Column(25).Width = 10.29;
        worksheet.Column(26).Width = 17.29;
        worksheet.Column(27).Width = 70.29;
        worksheet.Column(28).Width = 12.29;
        worksheet.Column(29).Width = 10.29;
        worksheet.Column(30).Width = 17.29;
        worksheet.Column(31).Width = 17.29;
        worksheet.Column(32).Width = 17.29;
        worksheet.Column(33).Width = 10.29;
        worksheet.Column(34).Width = 17.29;
        worksheet.Column(35).Width = 26.29;
        worksheet.Column(36).Width = 10.29;
        worksheet.Column(37).Width = 10.29;
        worksheet.Column(38).Width = 10.29;
        worksheet.Column(39).Width = 10.29;
        worksheet.Column(40).Width = 10.29;
        worksheet.Column(41).Width = 26.29;
        worksheet.Column(42).Width = 40.29;
        worksheet.Column(43).Width = 10.29;
        worksheet.Column(44).Width = 28.29;

        worksheet.Column(1).Style.NumberFormat.NumberFormatId = 49;
        worksheet.Column(9).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(10).Style.DateFormat.Format = "yyyy-MM-dd";
        worksheet.Column(13).Style.DateFormat.Format = "yyyy-MM-dd";

        worksheet.Column(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(14).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(19).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(20).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(25).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(28).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(29).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Column(43).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (int x = 0; x < cellIdx + 1; x++)
        {
            var ccnm = cellNm[x];
            if (worksheet.Cell(2, x + 1).Value.IsBlank) worksheet.Range(ccnm + "1:" + ccnm + "2").Merge();
            worksheet.Column(x + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            if (ccnm == "H" || ccnm == "L" || ccnm == "O" || ccnm == "Q" ||
                ccnm == "AB" || ccnm == "AG")
            {
                switch (ccnm)
                {
                    case "H":
                        xplus = 3;
                        break;
                    case "O":
                        xplus = 1;
                        break;
                    case "Q":
                        xplus = 8;
                        break;
                    case "AB":
                        xplus = 4;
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
            worksheet.Cell(dataRow, 8).Value = row.Emp_Status_Nm;
            worksheet.Cell(dataRow, 9).Value = row.HireDate.ToString() == "0001/01/01 00:00:00" ? "" : row.HireDate;
            worksheet.Cell(dataRow, 10).Value = row.RetireDate.ToString() == "0001/01/01 00:00:00" ? "" : row.RetireDate;
            worksheet.Cell(dataRow, 11).Value = row.Working_Period;
            worksheet.Cell(dataRow, 12).Value = row.BirthPlace;
            worksheet.Cell(dataRow, 13).Value = row.BirthDate.ToString() == "0001/01/01 00:00:00" ? "" : row.BirthDate;
            worksheet.Cell(dataRow, 14).Value = row.Age;
            worksheet.Cell(dataRow, 15).Value = row.Family_Card;
            worksheet.Cell(dataRow, 16).Value = row.NID;
            worksheet.Cell(dataRow, 17).Value = row.Phone;
            worksheet.Cell(dataRow, 18).Value = row.Prmnt_Address;
            worksheet.Cell(dataRow, 19).Value = row.RT;
            worksheet.Cell(dataRow, 20).Value = row.RW;
            worksheet.Cell(dataRow, 21).Value = row.Village;
            worksheet.Cell(dataRow, 22).Value = row.District;
            worksheet.Cell(dataRow, 23).Value = row.Region;
            worksheet.Cell(dataRow, 24).Value = row.Province;
            worksheet.Cell(dataRow, 25).Value = row.Postal_Hris;
            worksheet.Cell(dataRow, 26).Value = row.Email;
            worksheet.Cell(dataRow, 27).Value = row.Full_Address;
            worksheet.Cell(dataRow, 28).Value = row.Payment_Class;
            worksheet.Cell(dataRow, 29).Value = row.Tax_Status_Nm;
            worksheet.Cell(dataRow, 30).Value = row.Pers_Tax_Cd;
            worksheet.Cell(dataRow, 31).Value = row.BPJS_Kes_No;
            worksheet.Cell(dataRow, 32).Value = row.BPJS_Tk_No;
            worksheet.Cell(dataRow, 33).Value = row.Bank_Nm;
            worksheet.Cell(dataRow, 34).Value = row.Bank_Acc_No;
            worksheet.Cell(dataRow, 35).Value = row.Bank_Acc_Nm;
            worksheet.Cell(dataRow, 36).Value = row.Union_Nm;
            worksheet.Cell(dataRow, 37).Value = row.Martial_St;
            worksheet.Cell(dataRow, 38).Value = row.Religion;
            worksheet.Cell(dataRow, 39).Value = row.Education;
            worksheet.Cell(dataRow, 40).Value = row.IE_Pph_Flag;
            worksheet.Cell(dataRow, 41).Value = row.Mother;
            worksheet.Cell(dataRow, 42).Value = row.Retire_Class;
            worksheet.Cell(dataRow, 43).Value = row.Costct;
            worksheet.Cell(dataRow, 44).Value = row.Costct_Nm;

            worksheet.Row(dataRow).Height = 15;
            dataRow += 1;
        }

        return workbook;
    }
}