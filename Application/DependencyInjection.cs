using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using System.Reflection;
using Repository;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services) 
        {
            var thisAssembly = typeof(DependencyInjection).Assembly;

            // Set up mediatr for request distribution.
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(DependencyInjection)));

            // Add automapper for transforming repository objects into filtered DTOs
            services.AddAutoMapper(cfg => { }, thisAssembly);

            // Add fluent validator for validating inbound request DTOs
            services.AddValidatorsFromAssembly(thisAssembly);

            services.AddRepositoryLayer();

            return services;
        }
    }
}
