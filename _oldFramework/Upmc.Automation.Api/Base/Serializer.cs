using ServiceStack.Text;

namespace Upmc.Automation.Api.Base;

internal static class Serializer
{
    public static T Deserialize<T>(string json)
    {
        using (JsConfig.With(SerializerConfig))
        {
            JsConfig<Guid>.SerializeFn = guid => guid.ToString("D");
            return JsonSerializer.DeserializeFromString<T>(json);
        }
    }

    private static readonly Config SerializerConfig = new Config
    {
        TextCase = TextCase.SnakeCase
    };
}