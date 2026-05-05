using System.Data;
using HRReportServer.Business.Models.Entity.Administration;
using HRReportServer.Business.Models.Entity.BasicSetting;
using HRReportServer.Business.Models.Entity.MasterData;
using HRReportServer.Repositories.Contexts.Config.Administration;
using HRReportServer.Repositories.Contexts.Config.BasicSetting;
using HRReportServer.Repositories.Contexts.Config.MasterData;
using Microsoft.EntityFrameworkCore;

namespace HRReportServer.Repositories.Contexts;

public class HRReportContext : DbContext
{
    public HRReportContext(DbContextOptions<HRReportContext> options) : base(options)
    {
        base.ChangeTracker.AutoDetectChangesEnabled = true;
    }

    #region Administration
    public DbSet<User> Users { get; set; }
    #endregion

    #region BasicSetting
    public DbSet<CommonCode> CommonCodes { get; set; }
    #endregion

    #region MasterData
    public DbSet<Branch> Branchs { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region Administration
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        #endregion

        #region BasicSetting
        modelBuilder.ApplyConfiguration(new CommonCodeConfiguration());
        #endregion

        #region MasterData
        modelBuilder.ApplyConfiguration(new BranchConfiguration());
        #endregion

        base.OnModelCreating(modelBuilder);
    }
}