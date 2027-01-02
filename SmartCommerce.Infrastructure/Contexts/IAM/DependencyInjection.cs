using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartCommerce.Infrastructure.Contexts.IAM.Options;

namespace SmartCommerce.Infrastructure.Contexts.IAM;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddIamPersistence()
        {
            services.AddDbContext<IamDbContext>((provider, options) =>
                {
                    IamDatabaseOptions iamOptions = provider.GetRequiredService<IOptions<IamDatabaseOptions>>().Value;
                    options.UseNpgsql(iamOptions.ConnectionString, npgsql =>
                    {
                        npgsql.MigrationsAssembly(typeof(IamDbContext).Assembly.FullName);
                    });
                }
            );
            return services;
        }
    }
}