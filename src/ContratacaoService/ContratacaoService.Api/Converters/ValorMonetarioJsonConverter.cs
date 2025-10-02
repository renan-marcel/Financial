using SharedKernel.ValueObjects;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ContratacaoService.Api.Converters;

/// <summary>
/// Conversor JSON para o tipo ValorMonetario
/// </summary>
public class ValorMonetarioJsonConverter : JsonConverter<ValorMonetario>
{
    public override ValorMonetario Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            var valor = reader.GetDecimal();
            return ValorMonetario.Criar(valor);
        }

        throw new JsonException($"Não foi possível converter o valor para ValorMonetario. Token: {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, ValorMonetario value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Valor);
    }
}

/// <summary>
/// Conversor JSON para o tipo ValorMonetario nullable
/// </summary>
public class ValorMonetarioNullableJsonConverter : JsonConverter<ValorMonetario?>
{
    public override ValorMonetario? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.Number)
        {
            var valor = reader.GetDecimal();
            return ValorMonetario.Criar(valor);
        }

        throw new JsonException($"Não foi possível converter o valor para ValorMonetario?. Token: {reader.TokenType}");
    }

    public override void Write(Utf8JsonWriter writer, ValorMonetario? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteNumberValue(value.Value.Valor);
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}