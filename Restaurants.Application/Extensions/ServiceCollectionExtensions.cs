
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Restaurants.Application.Restaurants;



namespace Restaurants.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplication (this IServiceCollection services ) //extension method
        {
            var applicationAssembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));
            services.AddAutoMapper(applicationAssembly);
        }

    }
}
