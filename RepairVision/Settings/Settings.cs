using System;
using System.IO;
using GearsAPI.Settings;
using GearsAPI.Settings.Global;
using GearsAPI.Settings.World;
using Newtonsoft.Json;
using UnityEngine;
using Valgraves.Common;
using XMLData.Parsers;

namespace RepairVision
{
    public class Settings : IGearsModApi
    {
        private string _filePath;
        
        public readonly Category General = new Category("General");
        public readonly Category Colors = new Category("Colors");
        
        [JsonIgnore]
        public RepairVisionActions Actions;

        public Settings()
        {
            var exePath = Path.GetDirectoryName(typeof(Settings).Assembly.Location) ?? string.Empty;
            _filePath = Path.Combine(exePath, $"{nameof(Settings)}.json");
            
            try
            {
                Actions = RepairVisionActions.Instance;
                General.Bindings.Add(new HotKeyBinding("ToggleRepairVision", Actions.ToggleRepairVision, v => Save()));
            }
            catch (Exception e)
            {
                Logging.Error(e.ToString());
            }
            
            General.Settings.Add(new Setting<float>("DamageThreshold", .8f, v => Save()));
            General.Settings.Add(new Setting<int>("ScanRange", 25, v => Save()));
            
            Colors.Settings.Add(new ColorSetting("DamageColorLight", ColorParser.Parse("FFEB0430"), v => Save()));
            Colors.Settings.Add(new ColorSetting("DamageColorMedium", ColorParser.Parse("DB5B0030"), v => Save()));
            Colors.Settings.Add(new ColorSetting("DamageColorCritical", ColorParser.Parse("CC000030"), v => Save()));

            LoadSettings();
        }

        private void LoadSettings()
        {
            if (!File.Exists(_filePath)) return;
                
            //var loadedSettings = JsonConvert.DeserializeObject<Settings>(File.ReadAllText(_filePath));
        }
        
        public void InitMod(IGearsMod modInstance)
        {
            
        }
        
        public void OnGlobalSettingsLoaded(IModGlobalSettings modSettings)
        {
            Logging.Error("Loading RepairVision Gear Global Settings");

            IGlobalModSettingsTab general = modSettings.GetTab("General");
            General.BindSettings(general);
            
            IGlobalModSettingsTab colors = modSettings.GetTab("BlockColors");
            Colors.BindSettings(colors);

            RepairVision.Config.UpdateSettings(this);
        }

        public void OnWorldSettingsLoaded(IModWorldSettings worldSettings)
        {
            Logging.WriteLine("Loading RepairVision Gear World Settings");
        }
    }
}