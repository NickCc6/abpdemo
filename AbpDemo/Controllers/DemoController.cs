using AbpDemo.Application.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AbpDemo.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        private readonly ITenantService _tenantService;

        public DemoController(ITenantService tenantService)
        {
            _tenantService = tenantService;
        }

        public async Task<ActionResult> Test()
        {
            await _tenantService.Test();
            return Ok("ok");
        }
    }
}
