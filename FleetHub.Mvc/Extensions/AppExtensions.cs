using FleetHub.Data;
using FleetHub.Data.Extensions;
using FleetHub.Logic.Services;
using Microsoft.EntityFrameworkCore;

namespace FleetHub.Mvc.Extensions;

public static class AppExtensions
{
    public static void ConfigureAppServices(this WebApplicationBuilder builder)
    {
        builder.AddServiceDefaults();

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        builder.Services.AddDatabase(builder.Configuration.GetConnectionString("Default"));

        builder.Services.AddTransient<IVehicleService, VehicleService>();
    }

    public static void ConfigureApp(this WebApplication app)
    {
        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        if (app.Configuration.GetValue<bool>("RunMigrationsOnStartup", true))
        {
            app.ApplyDbMigrations();
        }

        if (app.Configuration.GetValue<bool>("SeedOnStartup", true))
        {
            app.Services.SeedDatabase();
        }
    }

    private static void ApplyDbMigrations(this IApplicationBuilder app)
    {
        using var services = app.ApplicationServices.CreateScope();
        var dbContext = services.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
    }
}
