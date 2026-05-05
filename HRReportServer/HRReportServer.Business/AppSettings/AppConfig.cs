namespace HRReportServer.Business.AppSettings
;

public class AppConfig
{
    public string Name { get; set; }
    public string Version { get; set; }
    public int? DBCommandTimeout { get; set; }
    public bool SQLLogging { get; set; }
    //public string BaseUrl { get; set; }
    //public string UploadStagingDir { get; set; }
    //public string UploadTargetDir { get; set; }
    public string DefUserPassword { get; set; }
    public string HelperPassKey { get; set; }
}