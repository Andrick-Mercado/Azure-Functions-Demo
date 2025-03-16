using System.Text.Json;

namespace Cojonux.Infrastructure.ExtMethods;

public static class MiExtensions
{
    public static string ToJsonCamelCase(this object obj)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        return JsonSerializer.Serialize(obj, options);
    }

    public static T FromJsonCamelCase<T>(this string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        return JsonSerializer.Deserialize<T>(json, options);
    }
}