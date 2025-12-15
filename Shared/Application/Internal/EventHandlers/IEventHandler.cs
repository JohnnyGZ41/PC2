using Practica2.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace Practica2.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
    
}