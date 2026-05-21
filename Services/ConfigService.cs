using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NetworkDriveMapper.Models;

namespace NetworkDriveMapper.Services
{
    public class ConfigService
    {
        private readonly string _configPath;

        public ConfigService()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appData, "NetworkDriveMapper");
            Directory.CreateDirectory(appFolder);
            _configPath = Path.Combine(appFolder, "config.json");
        }

        public List<DriveMapping> LoadMappings()
        {
            if (!File.Exists(_configPath))
                return new List<DriveMapping>();

            try
            {
                string json = File.ReadAllText(_configPath);
                return JsonConvert.DeserializeObject<List<DriveMapping>>(json) ?? new List<DriveMapping>();
            }
            catch
            {
                return new List<DriveMapping>();
            }
        }

        public void SaveMappings(List<DriveMapping> mappings)
        {
            string json = JsonConvert.SerializeObject(mappings, Formatting.Indented);
            File.WriteAllText(_configPath, json);
        }
    }
}
