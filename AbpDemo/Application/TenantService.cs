using AbpDemo.Application.Contracts;
using AbpDemo.Domain.Repositories;
using Volo.Abp.Application.Services;

namespace AbpDemo.Application
{
    public class TenantService : ApplicationService, ITenantService
    {
        private readonly ITenantRepository _repository;

        public TenantService(ITenantRepository repository)
        {
            _repository = repository;
        }

        public async Task Test()
        {
            await _repository.TestAsync();
        }
    }
}
