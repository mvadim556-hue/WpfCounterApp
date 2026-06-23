using System;
using System.IO;
using Newtonsoft.Json;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class JsonFileService
    {
        private readonly string _filePath;

        public JsonFileService()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            _filePath = Path.Combine(appFolder, "counter_data.json");
        }

        public void Save(CounterData data)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        public CounterData Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    return JsonConvert.DeserializeObject<CounterData>(json);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
            }
            return new CounterData { CounterValue = 0 };
        }
    }
}