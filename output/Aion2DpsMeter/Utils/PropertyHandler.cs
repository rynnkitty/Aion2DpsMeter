using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Aion2DpsMeter.Utils
{
    /// <summary>
    /// UTF-8 INI 파일 기반 설정 핸들러 (원본의 settings.properties 대체)
    /// </summary>
    public class PropertyHandler
    {
        private readonly string _filePath;
        private readonly Dictionary<string, string> _props = new Dictionary<string, string>();
        private readonly object _lock = new object();

        public PropertyHandler(string filePath = "settings.ini")
        {
            _filePath = filePath;
            Load();
        }

        private void Load()
        {
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "", Encoding.UTF8);
                return;
            }
            try
            {
                foreach (string line in File.ReadAllLines(_filePath, Encoding.UTF8))
                {
                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#") || trimmed.StartsWith(";"))
                        continue;
                    int idx = trimmed.IndexOf('=');
                    if (idx < 0) continue;
                    string key = trimmed.Substring(0, idx).Trim();
                    string val = trimmed.Substring(idx + 1).Trim();
                    _props[key] = val;
                }
            }
            catch { }
        }

        private void Save()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("# Aion2DpsMeter settings");
                foreach (var kv in _props)
                    sb.AppendLine($"{kv.Key}={kv.Value}");
                File.WriteAllText(_filePath, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        public string GetProperty(string key, string defaultValue = null)
        {
            lock (_lock)
            {
                return _props.TryGetValue(key, out string val) ? val : defaultValue;
            }
        }

        public void SetProperty(string key, string value)
        {
            lock (_lock)
            {
                _props[key] = value;
                Save();
            }
        }
    }
}
