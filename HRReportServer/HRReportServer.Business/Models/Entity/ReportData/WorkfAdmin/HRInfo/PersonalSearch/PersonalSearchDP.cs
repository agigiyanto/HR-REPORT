using System.ComponentModel.DataAnnotations;

namespace HRReportServer.Business.Models.Entity.ReportData.WorkfAdmin.HRInfo.PersonalSearch;

public class PersonalSearchDP
{
    [MaxLength(10)]
    public string Service_ID { get; set; }

    [MaxLength(5)]
    public string Company { get; set; }

    [MaxLength(20)]
    public string PersonID { get; set; }

    [MaxLength(20)]
    public string EmpID { get; set; }

    [MaxLength(20)]
    public string EmpNo { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(50)]
    public string Dept_Code { get; set; }

    [MaxLength(50)]
    public string Dept_Name { get; set; }

    [MaxLength(50)]
    public string Org_Cd { get; set; }

    [MaxLength(50)]
    public string Org_Nm { get; set; }

    [MaxLength(10)]
    public string Gender { get; set; }

    [MaxLength(50)]
    public string Job_Post_Nm { get; set; }

    public DateTime BirthDate { get; set; }

    public int Age { get; set; }

    [MaxLength(50)]
    public string BirthPlace { get; set; }

    [MaxLength(50)]
    public string Emp_Status_Nm { get; set; }

    public DateTime HireDate { get; set; }

    public DateTime RetireDate { get; set; }

    [MaxLength(30)]
    public string Working_Period { get; set; }

    [MaxLength(50)]
    public string Family_Card { get; set; }

    [MaxLength(50)]
    public string NID { get; set; }

    [MaxLength(30)]
    public string Phone { get; set; }

    [MaxLength(8000)]
    public string Prmnt_Address { get; set; }

    [MaxLength(3)]
    public string RT { get; set; }

    [MaxLength(3)]
    public string RW { get; set; }

    [MaxLength(50)]
    public string Village { get; set; }

    [MaxLength(50)]
    public string District { get; set; }

    [MaxLength(50)]
    public string Region { get; set; }

    [MaxLength(50)]
    public string Province { get; set; }

    public int Postal_Code { get; set; }

    public int Postal_Hris { get; set; }

    [MaxLength(20)]
    public string Payment_Class { get; set; }

    [MaxLength(10)]
    public string Tax_Status_Nm { get; set; }

    [MaxLength(30)]
    public string Pers_Tax_Cd { get; set; }

    [MaxLength(30)]
    public string BPJS_Kes_No { get; set; }

    [MaxLength(30)]
    public string BPJS_Tk_No { get; set; }

    [MaxLength(30)]
    public string Bank_Nm { get; set; }

    [MaxLength(30)]
    public string Bank_Acc_No { get; set; }

    [MaxLength(100)]
    public string Bank_Acc_Nm { get; set; }

    [MaxLength(100)]
    public string Union_Nm { get; set; }

    [MaxLength(30)]
    public string Martial_St { get; set; }

    [MaxLength(30)]
    public string Religion { get; set; }

    [MaxLength(150)]
    public string Education { get; set; }

    [MaxLength(30)]
    public string IE_Pph_Flag { get; set; }

    [MaxLength(100)]
    public string Mother { get; set; }

    [MaxLength(200)]
    public string Retire_Class { get; set; }

    [MaxLength(30)]
    public string Costct { get; set; }

    [MaxLength(150)]
    public string Costct_Nm { get; set; }

    [MaxLength(50)]
    public string Email { get; set; }

    [MaxLength(8000)]
    public string Full_Address { get; set; }
}