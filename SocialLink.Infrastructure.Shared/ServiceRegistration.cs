using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SocialLink.Core.Domain.Settings;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Infrastructure.Shared.Service;


namespace SocialLink.Infrastructure.Shared
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddSharedLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));


            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}
