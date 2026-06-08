using AbpDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AbpDemo.EntityFrameworkCore.PostgreSql.EntityMaps
{
    public class SysTenantMap : IEntityTypeConfiguration<SysTenant>
    {
        public void Configure(EntityTypeBuilder<SysTenant> builder)
        {
            builder.ToTable("sys_tenant");

            builder.Property("Id").HasColumnName("id").HasConversion(new StringToGuidConverter());
            builder.Property("Code").HasColumnName("code");
            builder.Property("ShortName").HasColumnName("short_name");
            builder.Property("FullName").HasColumnName("full_name");
            builder.Property("IsDeleted").HasColumnName("is_deleted").HasConversion(new BoolToZeroOneConverter<int>());

            builder.HasKey(h => h.Id);
        }
    }
}
