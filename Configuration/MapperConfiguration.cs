using NexMapper.Abstractions;
using NexMapper.Expressions;
using NexMapper.Internal;

namespace NexMapper.Configuration
{
    public class MapperConfiguration : IMapperConfigurationExpression
    {
        private readonly Dictionary<TypePair, TypeMap> _maps = new();

        public IMapExpression<TSource, TDestination> CreateMap<TSource, TDestination>()
        {
            var pair = new TypePair(typeof(TSource), typeof(TDestination));

            var map = new TypeMap(typeof(TSource), typeof(TDestination));
            _maps[pair] = map;

            return new MapExpression<TSource, TDestination>(map);
        }

        public TypeMap GetMap(Type source, Type destination)
        {
            var pair = new TypePair(source, destination);

            if (_maps.TryGetValue(pair, out var map))
                return map;

            throw new Exception($"Mapping not found: {source.Name} → {destination.Name}");
        }

        public void CompileMappings()
        {
            foreach (var map in _maps.Values)
            {
                map.CompiledDelegate = ExpressionBuilder.Build(map, this);
            }
        }
    }
}
