using NexMapper.Abstractions;
using System.Linq.Expressions;

namespace NexMapper.Configuration
{
    public class MapExpression<TSource, TDestination> : IMapExpression<TSource, TDestination>
    {
        private readonly TypeMap _typeMap;

        public MapExpression(TypeMap typeMap)
        {
            _typeMap = typeMap;
        }

        public IMapExpression<TSource, TDestination> ForMember(Expression<Func<TDestination, object>> destinationMember, Func<TSource, object> mapFunc)
        {
            var memberName = ((MemberExpression)(destinationMember.Body is UnaryExpression u ? u.Operand : destinationMember.Body)).Member.Name;

            _typeMap.CustomMappings[memberName] = src => mapFunc((TSource)src);

            return this;
        }

        public IMapExpression<TDestination, TSource> ReverseMap()
        {
            var reverse = new TypeMap(typeof(TDestination), typeof(TSource));

            foreach (var kv in _typeMap.CustomMappings)
            {
                var destProp = kv.Key;

                reverse.CustomMappings[destProp] = src => kv.Value(src);
            }

            _typeMap.ReverseMap = reverse;

            return new MapExpression<TDestination, TSource>(reverse);
        }
    }
}
