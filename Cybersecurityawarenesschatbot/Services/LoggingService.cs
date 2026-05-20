using Cybersecurityawarenesschatbot.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurityawarenesschatbot.Services
{
    public class LoggingService
    {
        private readonly string _filePath = "activitylog.json";

        public void Log(string action)
        {
            List<ActivityLogEntry> entries = Load();

            entries.Add(new ActivityLogEntry
            {
                Timestamp = DateTime.Now,
                Action = action
            });

            string json = JsonSerializer.Serialize(entries, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        public List<ActivityLogEntry> Load()
        {
            if (!File.Exists(_filePath))
                return new List<ActivityLogEntry>();

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<ActivityLogEntry>>(json)
                   ?? new List<ActivityLogEntry>();
        }
    }
}
