using System.Text.Json;

namespace clubmanager.Helpers
{
    public static class SessionExtensions
    {
        public static void Set<T>(this ISession s, string key, T value) =>
            s.SetString(key, JsonSerializer.Serialize(value));

        public static T? Get<T>(this ISession s, string key)
        {
            var json = s.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}