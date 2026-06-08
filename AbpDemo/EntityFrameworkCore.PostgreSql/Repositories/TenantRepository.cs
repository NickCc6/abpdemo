using AbpDemo.Domain.Entities;
using AbpDemo.Domain.Repositories;
using AbpDemo.EntityFrameworkCore.PostgreSql.DbContexts;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace AbpDemo.EntityFrameworkCore.PostgreSql.Repositories
{
    public class TenantRepository : Volo.Abp.Domain.Repositories.EntityFrameworkCore.EfCoreRepository<PostgreSqlDbContext, SysTenant>, ITenantRepository
    {
        public TenantRepository(IDbContextProvider<PostgreSqlDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }


        public async Task TestAsync()
        {
            var dbContext = await base.GetDbContextAsync();

            //SysTenant inherits Volo.Abp.ISoftDelete. is error
            var dbSet = dbContext.Set<SysTenant>();
            var query = dbSet.AsQueryable().AsNoTracking();

            //SysTenant does not inherit Volo.Abp.ISoftDelete. is success
            var query2 = dbSet.AsQueryable().Where(w => w.IsDeleted == false).AsNoTracking();

            var result = await query.ToListAsync();
        }
    }
}
