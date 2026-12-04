#region
using System.Text.Json;
using System.Text.Json.Serialization;
#endregion

namespace AL.SocketClient.Json.SystemTextJson;

/// <summary>
///     Reads the <c>code</c> key of a <c>start</c> frame, which is the code's source text when the character has code and
///     a bare boolean when it has none. Only the text is kept.
/// </summary>
public sealed class CodeTextConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
            return reader.GetString();

        reader.Skip();

        return null;
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options) => throw new NotSupportedException();
}