using System.Text.Json;
using System.Text.Json.Serialization;

namespace Control_Fertilizantes_Backend.Comun.Validacion;

// Igual que DecimalCatalogoJsonConverter, pero admite null para importes opcionales.
public sealed class DecimalOfertaJsonConverter : JsonConverter<decimal?>
{
    private static readonly DecimalCatalogoJsonConverter Conversor = new();

    public override decimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.Null ? null : Conversor.Read(ref reader, typeof(decimal), options);

    public override void Write(Utf8JsonWriter writer, decimal? value, JsonSerializerOptions options)
    {
        if (value is decimal numero) writer.WriteNumberValue(numero);
        else writer.WriteNullValue();
    }
}
