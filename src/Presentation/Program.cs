using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;
using FluentValidation;
using PruebaTecnica.Infrastructure.Persistence.Context;
using PruebaTecnica.Infrastructure.Persistence.Repositories;
using PruebaTecnica.Infrastructure.Middlewares;
using PruebaTecnica.Infrastructure.Extensions;
using PruebaTecnica.Infrastructure.Services;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Infrastructure.Persistence.Seeders;

namespace PruebaTecnica.Presentation
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            var connectionString = Configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ReservasDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IReservasDbContext>(provider =>
                provider.GetRequiredService<ReservasDbContext>());

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = false;
            })
            .AddEntityFrameworkStores<ReservasDbContext>()
            .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied";
            });

            services.AddHttpContextAccessor();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IReservaQueryService, ReservaQueryService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IAuditService, AuditService>();

            services.AddValidatorsFromAssembly(typeof(Startup).Assembly);

            services.AddMediatRWithBehaviors();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Los handlers de excepción de ASP.NET Core deben ir primero (más externos)
            // para que capturen los re-lanzamientos del middleware personalizado.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Middleware personalizado: solo intercepta API/Ajax; re-lanza para browser.
            app.UseExceptionHandling();

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            await SeedDatabaseAsync(host);
            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });

        private static async Task SeedDatabaseAsync(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var context     = scope.ServiceProvider.GetRequiredService<ReservasDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            await DataSeeder.SeedAsync(context, roleManager);
        }
    }
}
