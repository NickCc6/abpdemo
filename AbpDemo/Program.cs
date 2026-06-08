namespace AbpDemo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);
            builder.Services.ReplaceConfiguration(builder.Configuration);
            builder.Host.UseAutofac();
            await builder.Services.AddApplicationAsync<AbpDemoModule>();

            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
        }
    }
}
