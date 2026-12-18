using System;
using System.IO;
using Newtonsoft.Json;

namespace Valgraves.Common
{    
    public abstract class ValgravesConfig<TConfigType> where TConfigType : new()
    {
        private string configPath;
        
        protected abstract string ModName { get; }
        
        public LoggingLevel LoggingVerbosity { get; set; } = LoggingLevel.Error;
        
        protected ValgravesConfig()
        {
            var exePath = Path.GetDirectoryName(typeof(TConfigType).Assembly.Location) ?? string.Empty;
            configPath = Path.Combine(exePath, $"{typeof(TConfigType).Name}.json");
        }
        
        /// <summary>
        /// Loads a config file from JSON using the default format of:
        ///   [ModFolder]\[ConfigTypeName].json
        /// Ex: For RepairVisionConfig in the RepairVision mod it would load RepairVision\RepairVisionConfig.json
        /// </summary>
        /// <returns>The loaded version of the configuration object.</returns>
        public static TConfigType LoadFromJson() 
        {
            var exePath = Path.GetDirectoryName(typeof(TConfigType).Assembly.Location) ?? string.Empty;
            var configPath = Path.Combine(exePath, $"{typeof(TConfigType).Name}.json");
            if (File.Exists(configPath))
            {
                Logging.WriteLine($"Loading config file '{configPath}'");
                return JsonConvert.DeserializeObject<TConfigType>(File.ReadAllText(configPath));
            }
            
            Logging.Warning($"Failed to find config file '{configPath}'");
            return new TConfigType();
        }

        public void SaveToJson()
        {
            string jsonText = JsonConvert.SerializeObject(this,  Formatting.Indented);
            Logging.WriteLine($"Writing current config to '{configPath}'..");
            jsonText = $"// See https://github.com/GravenImageRD/valgraves-mods-7d2d/wiki/{ModName} for more information and help modifying this file.{Environment.NewLine}{jsonText}";
            File.WriteAllText(configPath, jsonText);
        }
    }
}