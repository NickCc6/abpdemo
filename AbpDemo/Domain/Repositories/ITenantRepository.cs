using AbpDemo.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace AbpDemo.Domain.Repositories
{
    public interface ITenantRepository : IRepository<SysTenant>
    {
        Task TestAsync();
    }
}
