using Microsoft.Extensions.DependencyInjection;
using Platform.Extensions;
using Platform.Extensions.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging
{
    public static class LoggerExtensions
    {
        public static IServiceCollection LoggeServiceSingleton(this IServiceCollection services)
        {
            ArgumentNullException.ThrowIfNull(services);
            return services.AddSingleton<ILogger, Logger>(sp=>new Logger(PathConfig.LoggerBasePath));
        }


        public static Logger GetLogger(IServiceProvider service) =>(Logger) service.GetRequiredService<ILogger>();
    }
}
