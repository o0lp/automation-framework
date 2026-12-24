using System.Text.Json;
using System.Text.Json.Serialization;

namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Handles axe target arrays that can contain either selector strings or nested selector arrays.
/// </summary>
public sealed class AxeTargetListJsonConverter : JsonConverter<List<string>>
{
    /// <summary>
    /// Reads axe target values from JSON.
    /// </summary>
    /// <param name="reader">The JSON reader.</param>
    /// <param name="typeToConvert">The target type.</param>
    /// <param name="options">Serializer options.</param>
    /// <returns>A normalized list of selector strings.</returns>
    public override List<string> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var targets = new List<string>();

        if (reader.TokenType == JsonTokenType.Null)
        {
            return targets;
        }

        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Axe target must be a JSON array.");
        }

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
            {
                return targets;
            }

            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    targets.Add(reader.GetString() ?? string.Empty);
                    break;
                case JsonTokenType.StartArray:
                    {
                        var nestedSelectors = new List<string>();

                        while (reader.Read())
                        {
                            if (reader.TokenType == JsonTokenType.EndArray)
                            {
                                break;
                            }

                            if (reader.TokenType == JsonTokenType.String)
                            {
                                nestedSelectors.Add(reader.GetString() ?? string.Empty);
                                continue;
                            }

                            if (reader.TokenType != JsonTokenType.Null)
                            {
                                throw new JsonException("Nested axe target selector must be a string value.");
                            }
                        }

                        if (nestedSelectors.Count > 0)
                        {
                            targets.Add(string.Join(" > ", nestedSelectors));
                        }

                        break;
                    }
                case JsonTokenType.Null:
                    break;
                default:
                    throw new JsonException("Axe target array contains an unsupported value.");
            }
        }

        throw new JsonException("Axe target array was not terminated correctly.");
    }

    /// <summary>
    /// Writes target values as a JSON string array.
    /// </summary>
    /// <param name="writer">The JSON writer.</param>
    /// <param name="value">The target values.</param>
    /// <param name="options">Serializer options.</param>
    public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();

        foreach (var selector in value)
        {
            writer.WriteStringValue(selector);
        }

        writer.WriteEndArray();
    }
}
