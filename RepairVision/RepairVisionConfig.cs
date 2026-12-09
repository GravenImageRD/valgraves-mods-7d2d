using System;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using Valgraves.Common;
using XMLData.Parsers;

namespace RepairVision
{
    public class ColorConverter : JsonConverter<Color>
    {
        public override void WriteJson(JsonWriter writer, Color value, JsonSerializer serializer)
        {
            int r = (int)(value.r * 255);
            int g = (int)(value.g * 255);
            int b = (int)(value.b * 255);
            writer.WriteValue($"{r:X2}{g:X2}{b:X2}FF");
        }

        public override Color ReadJson(JsonReader reader, Type objectType, Color existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            try
            {
                return ColorParser.Parse(reader.Value as string);
            }
            catch (Exception e)
            {
                Logging.Error(e.ToString());
            }

            return existingValue;
        }
    }
    
    public class RepairVisionConfig : ValgravesConfig<RepairVisionConfig>
    {
        protected override string ModName => "RepairVision";

        public string ToggleRepairVisionKeyBind { get; set; }
        public string ToggleTerrainBlocksKeyBind { get; set; } 
        
        public float DamageThreshold { get; set; }
        public int ScanRange { get; set; } = 25;

        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorLight { get; set; }
        
        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorMedium { get; set; }
        
        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorCritical { get; set; }

        public float MsPerFrame { get; set; } = 1f;

        public Color GetDamageColor(float hpPercent)
        {
            if (hpPercent > (DamageThreshold * 0.66f))
            {
                return DamageColorLight;
            }
            
            if (hpPercent > (DamageThreshold * 0.33f))
            {
                return DamageColorMedium;
            }
            
            return DamageColorCritical;
        }
    }
}