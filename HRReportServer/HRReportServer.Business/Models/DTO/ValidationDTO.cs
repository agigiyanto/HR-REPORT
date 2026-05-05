namespace HRReportServer.Business.Models.DTO;

public class ValidationDTO
{
        public int Code { get; set; }
        public string? Message { get; set; }
        public string? Status { get; set; }
        public object? Result { get; set; }
        public int ValidID { get; set; }
}