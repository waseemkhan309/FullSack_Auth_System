using Backend_Auth_System.Repository;
using Backend_Auth_System.Services;
using System.Runtime.CompilerServices;

namespace Backend_Auth_System.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection service) {

            // Repositories
            service.AddScoped<IUserRepository, UserRepository>();

            //Services
            service.AddScoped<IUserService, UserService>();

            return service;
        }
    }
}
