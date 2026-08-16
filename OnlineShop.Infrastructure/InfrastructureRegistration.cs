using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Domain.Repositories;
using OnlineShop.Infrastructure.Repositories.Authentication;

namespace OnlineShop.Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection service) 
        {
            service.AddScoped<IUserRepository, UserRepository>();
            return service;
        }
    }
}
