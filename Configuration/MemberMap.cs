namespace NexMapper.Configuration
{
    public class MemberMap
    {
        public string DestinationMember { get; set; }
        public Func<object, object> MapFunc { get; set; }
    }
}
