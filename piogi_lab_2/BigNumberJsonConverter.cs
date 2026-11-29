using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace piogi_lab_2
{
    // BigNumber без публичных полей сериализовался как {} — сохраняем строкой
    public class BigNumberJsonConverter : JsonConverter<BigNumber>
    {
        public override BigNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
                return new BigNumber(0);

            if (reader.TokenType == JsonTokenType.String)
                return BigNumber.Parse(reader.GetString());

            if (reader.TokenType == JsonTokenType.Number)
                return new BigNumber(reader.GetInt64());

            // старые битые сейвы вида {}
            if (reader.TokenType == JsonTokenType.StartObject)
            {
                reader.Skip();
                return new BigNumber(0);
            }

            throw new JsonException("Ожидалась строка или число для BigNumber");
        }

        public override void Write(Utf8JsonWriter writer, BigNumber value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value != null ? value.ToString() : "0");
        }
    }
}
