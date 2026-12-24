using MinimalApi;
using Microsoft.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args);

IHostBuilder CreateHostBuilder(string[] args)
{
    return Host.CreateDefaultBuilder(args)
    .ConfigureWebHostDefaults(webBuilder =>
    {
       webBuilder.UseStartup<Startup>(); 
    });
}

CreateHostBuilder(args).Build().Run();