using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.Messages.Email;

namespace Soenneker.Email.Dispatcher;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(EmailMessage))]
internal sealed partial class EmailJsonContext : JsonSerializerContext;
