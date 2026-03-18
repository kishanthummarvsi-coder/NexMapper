using NexMapper.Abstractions;
using NexMapper.Configuration;

namespace NexMapper.Execution
{
    public class Mapper : IMapper
    {
        private readonly MapperConfiguration _config;

        public Mapper(MapperConfiguration config)
        {
            _config = config;
        }

        public TDestination Map<TDestination>(object source)
        {
            return (TDestination)MapInternal(source, typeof(object), typeof(TDestination));
        }

        public TDestination Map<TSource, TDestination>(TSource source)
        {
            return (TDestination)MapInternal(source, typeof(TSource), typeof(TDestination));
        }

        private object MapInternal(object source, Type sourceType, Type destinationType)
        {
            if (source == null)
                return null;

            var map = _config.GetMap(sourceType, destinationType);

            if (map.CompiledDelegate == null)
                throw new Exception("Mapping not compiled.");

            return map.CompiledDelegate.DynamicInvoke(source);
        }
    }
}
