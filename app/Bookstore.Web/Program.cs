using Autofac.Extensions.DependencyInjection;
using Bookstore.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NLog;
using System;
using System.IO;

var logger = LogManager.Setup().LoadConfigurationFromFile("nlog.config").GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Use Autofac as DI container
    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    // Configure logging
    LoggingSetup.ConfigureLogging(builder.Logging, builder.Configuration);

    // Load configuration (including AWS SSM if needed)
    ConfigurationSetup.ConfigureConfiguration(builder.Configuration);

    // Configure MVC with global filters
    builder.Services.AddControllersWithViews(options =>
    {
        FilterConfig.RegisterGlobalFilters(options);
    });

    // Configure authentication
    AuthenticationConfig.ConfigureAuthentication(builder.Services, builder.Configuration);

    // Configure Autofac container
    var webRootPath = builder.Environment.WebRootPath ?? Path.Combine(builder.Environment.ContentRootPath, "Content");
    DependencyInjectionSetup.ConfigureContainer(builder, webRootPath);

    var app = builder.Build();

    // Configure middleware pipeline
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    else
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    // Register local auth middleware if not using AWS
    if (builder.Configuration["Services:Authentication"] != "aws")
    {
        app.UseMiddleware<Bookstore.Web.Helpers.LocalAuthenticationMiddleware>();
    }

    app.MapControllerRoute(
        name: "admin_area",
        pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
        defaults: new { area = "Admin" },
        constraints: null,
        dataTokens: new { area = "Admin" });

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Application startup failed.");
    throw;
}
finally
{
    LogManager.Shutdown();
}
