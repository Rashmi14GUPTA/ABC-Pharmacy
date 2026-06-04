using System.Text.Json;

namespace ABCPharmacy.API.Helpers
{
    public static class JsonFileHelper
    {
        private static readonly JsonSerializerOptions options =
            new()
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

        public static async Task<List<T>> ReadAsync<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            var json = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }

            return JsonSerializer.Deserialize<List<T>>(json, options)
                   ?? new List<T>();
        }

        public static async Task WriteAsync<T>(
            string filePath,
            List<T> data)
        {
            var json = JsonSerializer.Serialize(data, options);

            await File.WriteAllTextAsync(filePath, json);
        }
    }
}