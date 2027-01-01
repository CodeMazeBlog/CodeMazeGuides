using Paramore.Brighter;

namespace BrighterExample.Common;

public class PingCommandHandler : RequestHandler<PingCommand>
{
    public override PingCommand Handle(PingCommand command)
    {
        Console.WriteLine("[PingCommandHandler] >> Pong");

        return base.Handle(command);
    }
}
