using Paramore.Brighter;

namespace BrighterExample.Common;

public class PingEvent() : Event(Id.Random())
{
    public string Content { get; set; } = $"Ping at {DateTime.Now}";
}
