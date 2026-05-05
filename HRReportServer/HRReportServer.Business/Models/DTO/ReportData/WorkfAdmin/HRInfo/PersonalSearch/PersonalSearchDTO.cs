using System.Text.Json.Serialization;

namespace HRReportServer.Business.Models.DTO.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalSearchDTO
{
    [JsonIgnore]
    public string Service_ID { get; set; }
    public string Company { get; set; }
    public string PersonID { get; set; }
    public string EmpID { get; set; }
    public string EmpNo { get; set; }
    public string Name { get; set; }
    public string Dept_Code { get; set; }
    public string Dept_Name { get; set; }
    public string Org_Cd { get; set; }
    public string Org_Nm { get; set; }
    public string Gender { get; set; }
    public string Job_Post_Nm { get; set; }
    public DateTime BirthDate { get; set; }
    public int Age { get; set; }
    public string BirthPlace { get; set; }
    public string Emp_Status_Nm { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime RetireDate { get; set; }
    public string Working_Period { get; set; }
    public string Family_Card { get; set; }
    public string NID { get; set; }
    public string Phone { get; set; }
    public string Prmnt_Address { get; set; }
    public string RT { get; set; }
    public string RW { get; set; }
    public string Village { get; set; }
    public string District { get; set; }
    public string Region { get; set; }
    public string Province { get; set; }
    public int Postal_Code { get; set; }
    public int Postal_Hris { get; set; }
    public string Payment_Class { get; set; }
    public string Tax_Status_Nm { get; set; }
    public string Pers_Tax_Cd { get; set; }
    public string BPJS_Kes_No { get; set; }
    public string BPJS_Tk_No { get; set; }
    public string Bank_Nm { get; set; }
    public string Bank_Acc_No { get; set; }
    public string Bank_Acc_Nm { get; set; }
    public string Union_Nm { get; set; }
    public string Martial_St { get; set; }
    public string Religion { get; set; }
    public string Education { get; set; }
    public string IE_Pph_Flag { get; set; }
    public string Mother { get; set; }
    public string Retire_Class { get; set; }
    public string Costct { get; set; }
    public string Costct_Nm { get; set; }
    public string Email { get; set; }
    public string Full_Address { get; set; }
}