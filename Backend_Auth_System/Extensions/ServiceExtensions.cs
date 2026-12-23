using Backend_Auth_System.Repository.Auth_Repo;
using Backend_Auth_System.Repository.User_Repo;
using Backend_Auth_System.Services.AuthService;
using Backend_Auth_System.Services.fd_EmailService;
using Backend_Auth_System.Services.User;

namespace Backend_Auth_System.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection service) {

            ArgumentNullException.ThrowIfNull(service);

            // Repositories
           service.AddRepositories();

            // Services
           service.AddServices();

            return service;
        }


        public static IServiceCollection AddRepositories(this IServiceCollection service)
        {
            ArgumentNullException.ThrowIfNull(service);

            // Repositories
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<IAuthRepository, AuthRepository>();
            return service;
        }   


        public static IServiceCollection AddServices(this IServiceCollection service)
        {
            ArgumentNullException.ThrowIfNull(service);

            // Services
            service.AddScoped<IUserService, UserService>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddScoped<IEmailService, EmailService>();
            return service;
        }
    }
}
