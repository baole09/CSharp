using System.Text.Json;
namespace StoreLab.Helpers;
public static class SessionExtensions
{
    public static void SetObjectAsJson(this ISession session,string key,object value)
        =>session.SetString(key,JsonSerializer.Serialize(value));
    public static T? GetObjectFromJson<T>(this ISession session,string key)
    {
        var json=session.GetString(key);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
