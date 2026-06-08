using AbpDemo.Domain.Entities;
using AbpDemo.EntityFrameworkCore.PostgreSql.DbContexts;
using AbpDemo.EntityFrameworkCore.PostgreSql.Repositories;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application;
using Volo.Abp.AspNetCore;
using Volo.Abp.Autofac;
using Volo.Abp.Domain;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.DependencyInjection;
using Volo.Abp.EntityFrameworkCore.PostgreSql;
using Volo.Abp.Guids;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;

namespace AbpDemo
{
    [DependsOn(typeof(AbpAutofacModule)
        , typeof(AbpDddDomainSharedModule)
        , typeof(AbpDddDomainModule)
        , typeof(AbpDddApplicationContractsModule)
        , typeof(AbpDddApplicationModule)
        , typeof(AbpEntityFrameworkCorePostgreSqlModule)
        , typeof(AbpAspNetCoreModule)
        //, typeof(AbpMultiTenancyModule)
        )]
    public class AbpDemoModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Console.WriteLine(GetType().Name);
            var services = context.Services;
            var configuration = services.GetConfiguration();

            services.AddControllers();

            services.Configure<AbpSequentialGuidGeneratorOptions>(options =>
            {
                options.DefaultSequentialGuidType = SequentialGuidType.SequentialAsString;
            });
            services.Configure<AbpDbContextOptions>(options =>
            {
                options.Configure<PostgreSqlDbContext>(ctx =>
                {
                    ctx.UseNpgsql();
                });
            });
            context.Services.AddAbpDbContext<PostgreSqlDbContext>(optionsBuilder =>
            {
                if (optionsBuilder is AbpDbContextRegistrationOptions options)
                {
                    options.AddDefaultRepository<SysTenant>();//ABP Repository

                    options.AddRepository<SysTenant, TenantRepository>();
                }
            });
        }

        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            base.OnApplicationInitialization(context);

            var app = context.GetApplicationBuilder();
            var env = context.GetEnvironment();

            if (env.IsDevelopment())
            {

            }

            app.MapAbpStaticAssets();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            //app.UseMultiTenancy();
            app.UseEndpoints(configure =>
            {
                configure.MapControllers();
            });
        }
    }
}
