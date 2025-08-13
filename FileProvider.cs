
using System.IO;
using System.Text.Json;


namespace WeatherApp
{
    internal static class FileProvider
    {
        public static void Save(object data, string path)
        {
            string serializedInfo = JsonSerializer.Serialize(data);
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }
            File.WriteAllText(path, serializedInfo);
        }

        public static T Load <T>(string path)
        {
            if (!File.Exists(path))
            {
                return default;
            }
            var jsonString = File.ReadAllText(path);
            if (string.IsNullOrEmpty(jsonString))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(jsonString);
        }
    }
}
