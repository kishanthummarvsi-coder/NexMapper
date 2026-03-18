namespace NexMapper.Configuration
{
    public class TypeMap
    {
        public Type SourceType { get; }
        public Type DestinationType { get; }

        public Dictionary<string, Func<object, object>> CustomMappings { get; } = new();

        public Delegate CompiledDelegate { get; set; }

        public TypeMap(Type source, Type destination)
        {
            SourceType = source;
            DestinationType = destination;
        }

        public TypeMap ReverseMap { get; set; }
    }
}
