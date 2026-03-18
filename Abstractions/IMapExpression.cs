using System.Linq.Expressions;

namespace NexMapper.Abstractions
{
    public interface IMapExpression<TSource, TDestination>
    {
        IMapExpression<TSource, TDestination> ForMember(Expression<Func<TDestination, object>> destinationMember, Func<TSource, object> mapFunc);

        IMapExpression<TDestination, TSource> ReverseMap();
    }
}
