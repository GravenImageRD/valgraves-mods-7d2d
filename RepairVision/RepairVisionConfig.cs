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
            writer.WriteValue($"{r:X2}{g:X2}{b:X2}30");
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
        public string ToggleRepairVisionKeyBind { get; set; }
        public float DamageThreshold { get; set; }
        public int ScanRange { get; set; } = 25;

        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorLight { get; set; }
        
        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorMedium { get; set; } 
        
        [JsonConverter(typeof(ColorConverter))]
        public Color DamageColorCritical { get; set; }

        public float MsPerFrame { get; set; } = 1f;

        public void UpdateSettings()
        {
            GearsSettings settings = GearsSettings.Instance;
            DamageThreshold = settings.General.GetSettingValue<float>("DamageThreshold");
            ScanRange = settings.General.GetSettingValue<int>("ScanRange");
            DamageColorLight = settings.Colors.GetSettingValue<Color>("DamageColorLight").WithAlpha(0.15f);
            DamageColorMedium = settings.Colors.GetSettingValue<Color>("DamageColorMedium").WithAlpha(0.15f);
            DamageColorCritical = settings.Colors.GetSettingValue<Color>("DamageColorCritical").WithAlpha(0.15f);
            
            ToggleRepairVisionKeyBind = RepairVisionActions.Instance.ToggleRepairVision.Bindings.FirstOrDefault()?.GetBindingSourceString();
            Logging.Error($"RV Keybind: {ToggleRepairVisionKeyBind}");
            SaveToJson();
        }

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