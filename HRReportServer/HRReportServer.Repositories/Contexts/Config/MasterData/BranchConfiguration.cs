using HRReportServer.Business.Models.Entity.MasterData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRReportServer.Repositories.Contexts.Config.MasterData;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("MD_BRANCH", t => t.ExcludeFromMigrations());
        builder.HasKey(c => c.Branch_ID);
    }
}