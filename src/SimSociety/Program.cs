using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SimSociety;

HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(args);

hostApplicationBuilder.Services.Configure<SimSocietyGameOptions>(hostApplicationBuilder.Configuration.GetSection("SimSocietyGame"));

hostApplicationBuilder.Services.AddSingleton<SimSocietyGame>();

using (IHost host = hostApplicationBuilder.Build())
using (IServiceScope serviceScope = host.Services.CreateScope())
{
    serviceScope.ServiceProvider.GetRequiredService<SimSocietyGame>().Run();
}
