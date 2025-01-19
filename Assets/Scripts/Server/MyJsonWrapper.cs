using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

public class MyJsonWrapper
{
    private static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
    {
        ContractResolver = new DefaultContractResolver
        {
            NamingStrategy = new SnakeCaseNamingStrategy()
        }
    };

    public static string SerializeToSnakeCase<T>(T data)
    {
        return JsonConvert.SerializeObject(data, settings);
    }

    public static T DeserializeFromSnakeCase<T>(string json)
    {
        return JsonConvert.DeserializeObject<T>(json, settings);
    }

    public static T DeserializeJson<T>(string json)
    {
        return JsonConvert.DeserializeObject<T>(json);
    }
}
