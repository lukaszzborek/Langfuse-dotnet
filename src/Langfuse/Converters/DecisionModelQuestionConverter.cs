using System.Text.Json;
using System.Text.Json.Serialization;
using zborek.Langfuse.Models.Evaluation;

namespace zborek.Langfuse.Converters;

/// <summary>
///     Deserializes <see cref="DecisionModelQuestion" /> based on the "type" discriminator property, regardless of
///     its position in the JSON object.
/// </summary>
internal class DecisionModelQuestionConverter : JsonConverter<DecisionModelQuestion>
{
    public override DecisionModelQuestion? Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;

        if (!root.TryGetProperty("type", out var typeProperty))
        {
            throw new JsonException(
                $"{nameof(DecisionModelQuestion)} JSON is missing the 'type' discriminator property");
        }

        var type = typeProperty.GetString();
        return type switch
        {
            "choice" => root.Deserialize<DecisionModelChoiceQuestion>(options),
            "score" => root.Deserialize<DecisionModelScoreQuestion>(options),
            "boolean" => root.Deserialize<DecisionModelBooleanQuestion>(options),
            _ => throw new JsonException($"Unknown decision-model question type '{type}'")
        };
    }

    public override void Write(Utf8JsonWriter writer, DecisionModelQuestion value, JsonSerializerOptions options)
    {
        // The [JsonConverter] attribute on the abstract base is not applied to derived types, so this does not
        // recurse.
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
