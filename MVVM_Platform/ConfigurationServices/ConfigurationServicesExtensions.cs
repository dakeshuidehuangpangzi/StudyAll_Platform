using Microsoft.Extensions.DependencyInjection;

namespace ConfigurationServices
{
    public static class ConfigurationServicesExtensions
    {
        public static IServiceCollection ConfigurationServiceSingleton(this  IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);
            return services.AddSingleton<IConfigurationService,ConfigurationService>();
        }

        public static ConfigurationService GetConfiguration(this IServiceProvider services)
        {
            return (ConfigurationService)services.GetRequiredService<IConfigurationService>();
        }

    }
}
