using API.Infrastructure.Interfaces;
using API.Infrastructure.Services;
using API.Repository.Interfaces;
using API.Repository.Persistence;
using API.Repository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace API.Infrastructure.Extensions;

public static class ApplicationServiceCollection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddServices()
        {
            services.AddScoped<ICredentialGroupService, CredentialGroupService>();
            services.AddScoped<ICredentialService, CredentialService>();
            return services;
        }

        public IServiceCollection AddRepositories()
        {
            services.AddScoped<ICredentialGroupRepository, CredentialGroupRepository>();
            services.AddScoped<ICredentialRepository, CredentialRepository>();
            return services;
        }

        public IServiceCollection AddPasswordEncryptors()
        {
            services.AddScoped<IPasswordEncryptor, AesPasswordEncryptor>();
            
            return services;
        }
    }
}