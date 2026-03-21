using System.Text.Json.Serialization;
using Cojonux.Domain.Common;

namespace Cojonux.Domain.Entities;

public class Employee : AuditableEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = string.Empty;
}