using Volo.Abp.Domain.Entities;

namespace AbpDemo.Domain.Entities
{
    public class SysTenant : Entity, Volo.Abp.ISoftDelete
    {
        public string Id { get; set; } = string.Empty;

        public string? Code { get; set; }

        public string? ShortName { get; set; }

        public string? FullName { get; set; }

        public bool IsDeleted { get; set; }

        public override object?[] GetKeys()
        {
            return [Id];
        }
    }
}
