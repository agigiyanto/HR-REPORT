using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace HRReportServer.Repositories.Contexts.Dapper;

public class HRReportDapper
{
    private readonly IConfiguration _config;
    private readonly string _connString;

    public HRReportDapper(IConfiguration config)
    {
        _config = config;
        _connString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? _config.GetConnectionString("HRReportConnection");
    }

    public IDbConnection HRReportConnection()
    {
        var connectionString = _connString; //_config.GetConnectionString("HRReportConnection");
        return new SqlConnection(connectionString);
    }
}