using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MagnoliaTest.Utilities
{
    /// <summary>
    /// Loads testData.json once and exposes both:
    ///  - dynamic sections (Url, Login, Search, Booking) for backward compatibility
    ///  - typed getters: GetString/GetInt/GetBool/Get<T>
    /// </summary>
    public static class TestData
    {
        private static readonly object _lock = new();
        private static JObject _root;
        private static dynamic _dynamic;

        static TestData()
        {
            Load();
        }

        private static void Load()
        {
            var json = File.ReadAllText("testData.json");
            _root = JObject.Parse(json);
            _dynamic = JsonConvert.DeserializeObject(json);
        }

        public static void Reload()
        {
            lock (_lock) Load();
        }

        public static dynamic Url => _dynamic.Url;
        public static dynamic Login => _dynamic.Login;
        public static dynamic Search => _dynamic.Search;
        public static dynamic Booking => _dynamic.Booking;
        public static dynamic NavigationCases => _dynamic.NavigationCases;
        public static dynamic SearchCases => _dynamic.SearchCases;

        /// Returns defaultValue if the token is missing or cannot be converted.
        public static T Get<T>(string path, T defaultValue = default)
        {
            var token = _root.SelectToken(path);
            if (token == null || token.Type == JTokenType.Null) return defaultValue;
            try { return token.ToObject<T>(); }
            catch { return defaultValue; }
        }

        public static string GetString(string path, string @default = "") => Get<string>(path, @default);
        public static int GetInt(string path, int @default = 0) => Get<int>(path, @default);
        public static bool GetBool(string path, bool @default = false) => Get<bool>(path, @default);
    }
}
