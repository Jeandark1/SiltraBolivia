using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Services;
using System.Reflection;
using AutoMapper;
using CargoApi.Application.Mapping;
using CargoApi.Application.Interfaces.Repositories;


namespace CargoApi.Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {

            // Servicios de aplicación  
            services.AddScoped<IUserService, UserService>();

            // Servicio de Driver
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IClientService, ClientService>();    

            // Servicio de DriverDocument
            services.AddScoped<IDriverDocumentService, DriverDocumentService>();

            // Servicio de CompanyDocument
            services.AddScoped<ICompanyDocumentService, CompanyDocumentService>();

            // Servicio de BanckAccount
            services.AddScoped<IBankAccountService, BankAccountService>();

            // Servicio de Vehicle
            services.AddScoped<IVehicleService, VehicleService>();

            // Servicio de VehicleDocument
            services.AddScoped<IVehicleDocumentService, VehicleDocumentService>();

            // Servicio de CompanyLegalRepresentative
            services.AddScoped<ICompanyLegalRepresentativeService, CompanyLegalRepresentativeService>();

            // Servicio de CargoLoad
            services.AddScoped<ICargoLoadService, CargoLoadService>();

            //Servicio de PackageLoad
            services.AddScoped<IPackageLoadService, PackageLoadService>();

            //Servicio de Pricing
            services.AddScoped<IPricingService, PricingService>();


            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddAutoMapper(typeof(BankAccountMappingProfile));




            //linea

            /* services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IVehicleService, VehicleService>();
            */

            //AutoMapper - asegurémonos de configurarlo correctamente

            /* services.AddAutoMapper(typeof(ApplicationServiceExtensions).Assembly);

             services.AddAutoMapper(typeof(UserMappingProfile));
             services.AddAutoMapper(typeof(DriverMappingProfile));
             services.AddAutoMapper(typeof(CompanyMappingProfile));*/

            return services;
        }
    }
}
