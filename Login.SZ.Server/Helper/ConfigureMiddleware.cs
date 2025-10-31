using Login.SZ.Server.Data.Contexts;
using Login.SZ.Server.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;

namespace Login.SZ.Server.Helper
{
    public static class ConfigureMiddleware
    {
        public static async Task<WebApplication> ConfigureMiddlewareAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var services = scope.ServiceProvider;
                var identityContext = services.GetRequiredService<StoreIdentityDbContext>();
                var userManager = services.GetRequiredService<UserManager<AppUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                var logger = loggerFactory.CreateLogger<Program>();

                try
                {
                    await identityContext.Database.MigrateAsync();
                    await StoreIdentityDbContextSeed.SeedAppUserAsync(userManager, roleManager);
                    logger.LogInformation("Database migration and seeding completed successfully.");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred during database migration or seeding!");
                    throw; // Re-throw to be caught by outer try-catch
                }

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Login API V1");
                        // Configure Swagger UI to work better with different browsers
                        c.ConfigObject.AdditionalItems["syntaxHighlight"] = new Dictionary<string, object>
                        {
                            ["activated"] = true
                        };
                    });
                }

                app.UseStatusCodePagesWithReExecute("/error/{0}");

                // Serve static files
                app.UseStaticFiles();

                // Enable HTTPS Redirection
                app.UseHttpsRedirection();

                // Authentication & Authorization
                app.UseAuthentication();
                app.UseAuthorization();

                // CORS
                app.UseCors("MyPolicy");

                // Controllers
                app.MapControllers();

                logger.LogInformation("Application middleware configured successfully.");
                return app;
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetService<ILogger<Program>>();
                logger?.LogError(ex, "An error occurred while configuring the application!");
                throw; // Re-throw the exception to ensure it's properly handled by the hosting environment
            }
        }
    }
}