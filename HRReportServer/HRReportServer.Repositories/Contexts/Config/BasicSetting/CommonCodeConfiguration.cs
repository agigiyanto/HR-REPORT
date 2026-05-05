using HRReportServer.Business.Models.Entity.BasicSetting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRReportServer.Repositories.Contexts.Config.BasicSetting;

public class CommonCodeConfiguration : IEntityTypeConfiguration<CommonCode>
{
    public void Configure(EntityTypeBuilder<CommonCode> builder)
    {
        builder.ToTable("BS_COMMON_CODE_01", t => t.ExcludeFromMigrations());
        builder.HasKey(c => new { c.Common_ID, c.Line_ID });
    }
}