using Microsoft.Extensions.DependencyInjection;
using UI.Application.Services;

namespace UI.Application.Extensions;

public static class ApplicationServiceCollection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddStateServices()
        {
            services.AddScoped<CredentialStateService>();
            services.AddScoped<CredentialGroupStateService>();
            return services;
        }
    }
}