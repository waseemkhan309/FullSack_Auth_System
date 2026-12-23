
using Backend_Auth_System.Exceptions;
using Backend_Auth_System.Extensions;
using Backend_Auth_System.Models;
using Scalar.AspNetCore;


namespace Backend_Auth_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddApplicationServices();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            // Bind EmailSettings from appsettings.json
            builder.Services.Configure<EmailSettings>(
                builder.Configuration.GetSection("EmailSetting"));

            // Swagger services
            builder.Services.AddEndpointsApiExplorer();

            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseExceptionHandler();
            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
