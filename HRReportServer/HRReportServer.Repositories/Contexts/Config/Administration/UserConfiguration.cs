using HRReportServer.Business.Models.Entity.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRReportServer.Repositories.Contexts.Config.Administration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("BS_USER", t => t.ExcludeFromMigrations());
        builder.HasKey(c => c.Person_ID);
    }
}
