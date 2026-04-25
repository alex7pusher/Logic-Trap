using Modules.Mediator;
using SeekAndSort.Runtime.AppCore.States;

namespace SeekAndSort.Runtime.Mediator.Commands
{
    public record GoToLevelResultCommand(LevelResultPayload Payload) : IRequest;
}