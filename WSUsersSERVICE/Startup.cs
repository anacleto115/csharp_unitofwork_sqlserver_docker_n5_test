using LIBApplicationContext.Applications;
using LIBApplicationContext.Commands;
using LIBApplicationContext.Queries;
using LIBApplicationCore.Applications;
using LIBApplicationCore.Commands;
using LIBApplicationCore.Queries;
using LIBDataContext;
using LIBDataContext.Repositories;
using LIBDataCore;
using LIBDomainContext;
using LIBDomainEntities;
using LIBServiceCore;
using LIBUtilities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WSUsersSERVICE.Controllers;

namespace WSUsersSERVICE
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public static IConfiguration Configuration { set; get; }
        public static IServiceCollection ServiceCollection { set; get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();
            services.AddControllers();
            services.AddScoped<IConfigurationManager, ConfigurationManager>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Repositories
            services.AddScoped<IRepository<Employees>, EmployeesRepository>();
            services.AddScoped<IRepository<Permissions>, PermissionsRepository>();
            services.AddScoped<IRepository<PermissionTypes>, PermissionTypesRepository>();
            services.AddScoped<IRepository<PermissionPerEmployees>, PermissionPerEmployeesRepository>();
            // Applications
            services.AddScoped<IKafkaApplication, KafkaApplication>();
            services.AddScoped<IEmployeesApplication, EmployeesApplication>();
            services.AddScoped<IEmployeesQuery, EmployeesQuery>();
            services.AddScoped<IEmployeesCommand, EmployeesCommand>();
            services.AddScoped<IPermissionsApplication, PermissionsApplication>();
            services.AddScoped<IPermissionsQuery, PermissionsQuery>();
            services.AddScoped<IPermissionsCommand, PermissionsCommand>();
            services.AddScoped<IPermissionTypesApplication, PermissionTypesApplication>();
            services.AddScoped<IPermissionTypesQuery, PermissionTypesQuery>();
            services.AddScoped<IPermissionTypesCommand, PermissionTypesCommand>();
            services.AddScoped<IPermissionPerEmployeesApplication, PermissionPerEmployeesApplication>();
            services.AddScoped<IPermissionPerEmployeesQuery, PermissionPerEmployeesQuery>();
            services.AddScoped<IPermissionPerEmployeesCommand, PermissionPerEmployeesCommand>();
            services.Configure<IISServerOptions>(x => { x.AllowSynchronousIO = true; });
            ServiceCollection = services;
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
