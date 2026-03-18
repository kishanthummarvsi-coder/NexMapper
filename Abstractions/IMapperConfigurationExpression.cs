namespace NexMapper.Abstractions
{
    public interface IMapperConfigurationExpression
    {
        IMapExpression<TSource, TDestination> CreateMap<TSource, TDestination>();
    }
}
