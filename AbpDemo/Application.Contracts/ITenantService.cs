using Volo.Abp.Application.Services;

namespace AbpDemo.Application.Contracts
{
    public interface ITenantService : IApplicationService
    {
        Task Test();
    }
}
