using System.Text.Json.Serialization;
using Velox.Api.Models;
using Velox.Api.Models.Requests;

namespace Velox.Api.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive =  true)]
[JsonSerializable(typeof(Item))]
[JsonSerializable(typeof(List<Item>))]
[JsonSerializable(typeof(IReadOnlyList<Item>))]
[JsonSerializable(typeof(JsonItems))]
[JsonSerializable(typeof(CreateItemRequest))]
public partial class AppJsonSerializerContext : JsonSerializerContext
{
}
