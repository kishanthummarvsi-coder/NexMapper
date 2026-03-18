using Microsoft.Extensions.DependencyInjection;
using NexMapper.Abstractions;
using NexMapper.Configuration;
using NexMapper.Execution;

namespace NexMapper.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddNexMapper(this IServiceCollection services, Action<MapperConfiguration> configAction)
        {
            var config = new MapperConfiguration();
            configAction(config);

            config.CompileMappings();

            services.AddSingleton(config);
            services.AddSingleton<IMapper, Mapper>();

            return services;
        }
    }
}
