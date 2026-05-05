using System.Xml.Linq;
using AutoMapper;
using ClosedXML.Excel;
using HRReportServer.Business.Models.DTO;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData;
using HRReportServer.Business.Models.DTO.ReportData.TimeLabor.DailyWorkTime.SalaryClaimData.Request;
using HRReportServer.Commons.Interfaces.Repositories.Unity.Dapper;
using HRReportServer.Commons.Interfaces.Services.ReportData.TimeLabor.DailyWorkTime;

namespace HRReportServer.Services.Transactions.ReportData.TimeLabor.DailyWorkTime;

public class SalaryClaimDataService : ISalaryClaimDataService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWorkDp _unitOfWorkDp;

    public SalaryClaimDataService(
        IMapper mapper,
        IUnitOfWorkDp unitOfWorkDp)
    {
        _mapper = mapper;
        _unitOfWorkDp = unitOfWorkDp;
    }

    public async Task<IEnumerable<SalaryClaimDataDTO>> GetSalaryClaimDataByParamAsync(SalaryClaimDataRequestDTO salClaReqDTO)
    {
        var salClaimData = await _unitOfWorkDp.SalaryClaimDataRepository
            .GetSalaryClaimDataByParamAsync(salClaReqDTO);

        var data = _mapper.Map<IEnumerable<SalaryClaimDataDTO>>(salClaimData);
        return data;
    }

    public async Task<ValidationDTO> SaveSalaryClaimDataAsync(SalaryClaimDataEntryDTO salClaimDTO)
    {
        var validationResult = new ValidationDTO();

        try
        {
            XElement xmlElements = new XElement("SalaryClaimEntry",
                                   new XElement("SalaryClaim",
                                       new XElement("BranchID", salClaimDTO.BranchID),
                                       new XElement("SC_Period", salClaimDTO.SC_Period),
                                       new XElement("Created_By", salClaimDTO.Created_By),
                                       from d in salClaimDTO.SalaryClaim01
                                       select new XElement("SalaryClaim_01",
                                              new XElement("SC_Date", d.SC_Date.ToString("yyyy-MM-dd")),
                                              new XElement("EmpID", d.EmpID),
                                              new XElement("Nominal", d.Nominal),
                                              new XElement("SCType", d.SCType),
                                              new XElement("Description", d.Description),
                                              new XElement("Note", d.Note),
                                              new XElement("IsSuspend", d.IsSuspend))
                                   ));
            
            var result = await _unitOfWorkDp.SalaryClaimDataRepository
                .SaveSalaryClaimDataAsync(xmlElements);

            if (result != null)
            {
                validationResult.Code = result.Code;
                validationResult.Status = result.Status;
                validationResult.Message = result.Message;
                validationResult.Result = result.Result;
                validationResult.ValidID = result.ValidID;
            }
        }
        catch (Exception ex)
            {
                validationResult.Code = 500;
                validationResult.Status = "error";
                validationResult.Message = ex.Message;
                validationResult.Result = "";
                validationResult.ValidID = 0;
            }

            return validationResult;
    }

    public async Task<XLWorkbook> SalaryClaimDataExportExcelAsync(XLWorkbook workbook, SalaryClaimDataFileRequestDTO salClaReqDTO)
    {
        string[] cellNm = new string[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N" };

        var worksheet = workbook.Worksheets.Add("Salary Claim Data");
        var data = salClaReqDTO.DocumentFiles;

        return workbook;
    }
}