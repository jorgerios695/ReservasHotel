using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FluentValidation;
using Planificacion.Infrastructure.Persistence.Context;
using Planificacion.Infrastructure.Persistence.Repositories;
using Planificacion.Infrastructure.Middlewares;
using Planificacion.Infrastructure.Extensions;
using Planificacion.Core.Entities;
using Planificacion.Application.Common.Mappings;

namespace Planificacion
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
            // Controllers
            services.AddControllersWithViews();

            // DbContext
            var connectionString = Configuration.GetConnectionString("DefaultConnection");
            services.AddSingleton<IPlanificacionDbContext>(new PlanificacionDbContext(connectionString));

            // Repositorio genérico
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // FluentValidation
            services.AddValidatorsFromAssembly(typeof(Startup).Assembly);

            // MediatR con Behaviors
            services.AddMediatRWithBehaviors();

            // Mapster
            ProyectoMapping.RegisterMappings();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Middleware de excepciones
            app.UseExceptionHandling();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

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
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
