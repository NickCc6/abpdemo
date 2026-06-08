using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace AbpDemo.EntityFrameworkCore.PostgreSql.DbContexts
{
    [ConnectionStringName("Default")]
    public class PostgreSqlDbContext : AbpDbContext<PostgreSqlDbContext>
    {
        public PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostgreSqlDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        protected override void ConfigureBaseProperties<TEntity>(ModelBuilder modelBuilder, IMutableEntityType mutableEntityType)
        {
            base.ConfigureBaseProperties<TEntity>(modelBuilder, mutableEntityType);
            var b = modelBuilder.Entity<TEntity>();

            //Since entityTypeBuilder.ConfigureByConvention(); overrides IEntityTypeConfiguration, we reconfigure the settings.
            if (b.Metadata.ClrType.IsAssignableTo<ISoftDelete>())
            {
                b.Property(nameof(ISoftDelete.IsDeleted))
                    .IsRequired()
                    .HasDefaultValue(false)
                    .HasColumnName("is_deleted")
                    .HasConversion<int>();
            }
        }
    }
}
