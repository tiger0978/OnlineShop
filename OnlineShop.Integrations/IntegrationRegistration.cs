using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Integrations.Clients;
using OnlineShop.Integrations.Models.Enums;
using OnlineShop.Integrations.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Integrations
{
    public static class IntegrationRegistration
    {
        public static IServiceCollection AddExternalIntegrations(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKeyedScoped<IApiClient, LineApiClient>(AuthenticationType.Line);
            services.AddKeyedScoped<IApiClient, FacebookApiClient>(AuthenticationType.Facebook);
            services.AddKeyedScoped<IApiClient, GoogleApiClient>(AuthenticationType.Google);


            services.AddKeyedScoped<IAuthenticationService, LineAuthenticationService>(AuthenticationType.Line);
            services.AddKeyedScoped<IAuthenticationService, FacebookeAuthenticationService>(AuthenticationType.Facebook);
            services.AddKeyedScoped<IAuthenticationService, GoogleAuthenticationService>(AuthenticationType.Google);


            services.AddHttpClient<LineApiClient>(client =>
            {
                client.BaseAddress = new Uri(configuration.GetSection("Integrations:Line:BaseUrl").Value);
                client.Timeout = TimeSpan.FromSeconds(30); 
            });
            services.AddHttpClient<FacebookApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://graph.facebook.com/v20.0/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            services.AddHttpClient<GoogleApiClient>(client =>
            {
                client.BaseAddress = new Uri("https://oauth2.googleapis.com/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }
    }
}
