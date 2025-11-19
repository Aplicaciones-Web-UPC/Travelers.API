using Travelers.API.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace Travelers.API.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
    
}