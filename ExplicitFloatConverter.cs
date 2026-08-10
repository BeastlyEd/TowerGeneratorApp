using System;
using System.Text.Json;
using System.Text.Json.Serialization;

//Online Code

public class ExplicitFloatConverter : JsonConverter<float>
{
    public override float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.GetSingle();
    }

    public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
    {
        // Forces numbers to always write with at least one decimal place (e.g., 25 becomes 25.0)
        writer.WriteNumberValue(float.Parse(value.ToString("0.0")));
    }
}