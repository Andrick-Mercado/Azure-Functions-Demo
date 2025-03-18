using Cojonux.Domain.Common;
using Cojonux.Domain.Entities;

namespace Cojonux.Domain.Events;

public class TodoItemCreatedEvent : DomainEvent
{
    public TodoItemCreatedEvent(TodoItem item)
    {
        Item = item;
    }

    public TodoItem Item { get; }
}