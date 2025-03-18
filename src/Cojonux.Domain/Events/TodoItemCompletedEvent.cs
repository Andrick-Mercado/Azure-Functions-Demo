using Cojonux.Domain.Common;
using Cojonux.Domain.Entities;

namespace Cojonux.Domain.Events;

public class TodoItemCompletedEvent : DomainEvent
{
    public TodoItemCompletedEvent(TodoItem item)
    {
        Item = item;
    }

    public TodoItem Item { get; }
}