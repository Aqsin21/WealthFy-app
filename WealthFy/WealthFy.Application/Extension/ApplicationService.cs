using Microsoft.Extensions.DependencyInjection;
using WealthFy.Application.Services.Abstract;
using WealthFy.Application.Services.Concrete;
namespace WealthFy.Application.Extension
{
    public static class ApplicationService
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITokenService, TokenService>();
            return services;
        }
    }
}
