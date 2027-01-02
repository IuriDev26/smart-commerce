using SmartCommerce.Infrastructure.Contexts.IAM;
using SmartCommerce.Infrastructure.Contexts.IAM.Options;

namespace SmartCommerce.Api;

public static class Configuration
{
    extension(IServiceCollection services)
    {

        public IServiceCollection AddServices()
        {
            services.AddOptions();
            services.AddPersistence();
            return services;
        }
        
        private IServiceCollection AddOptions()
        {
            services
                .AddOptions<IamDatabaseOptions>()
                .BindConfiguration(IamDatabaseOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();
            
            return services;
        }
        
        private IServiceCollection AddPersistence()
        {
            services.AddIamPersistence();
            return services;
        }
    }
}