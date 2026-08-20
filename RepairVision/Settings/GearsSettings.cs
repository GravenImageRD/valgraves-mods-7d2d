using System;
using GearsAPI.Settings;
using GearsAPI.Settings.Global;
using GearsAPI.Settings.World;
using Newtonsoft.Json;
using UnityEngine;
using Valgraves.Common;
using XMLData.Parsers;

namespace RepairVision
{
    public class GearsSettings : IGearsModApi
    {
        public static GearsSettings Instance { get; private set; }
        
        public readonly Category General = new Category("General");
        public readonly Category Colors = new Category("Colors");
        
        [JsonIgnore]
        public RepairVisionActions Actions;

        private Color ParseGearsColor(string color)
        {
            var tokens = color.Split(',');
            return new Color(int.Parse(tokens[0]) / 255.0f, int.Parse(tokens[1]) / 255.0f, int.Parse(tokens[2]) / 255.0f);
        }
        
        public GearsSettings()
        {
            try
            {
                Actions = RepairVisionActions.Instance;
                General.Bindings.Add(new HotKeyBinding("ToggleRepairVision", Actions.ToggleRepairVision, UpdateToggleKeyBind));
                General.Settings.Add(new Setting<float>("DamageThreshold", .8f));
                General.Settings.Add(new Setting<int>("ScanRange", 25));
            
                Colors.Settings.Add(new Setting<Color>("DamageColorLight", ColorParser.Parse("FFEB0430"), ParseGearsColor));
                Colors.Settings.Add(new Setting<Color>("DamageColorMedium", ColorParser.Parse("DB5B0030"), ParseGearsColor));
                Colors.Settings.Add(new Setting<Color>("DamageColorCritical", ColorParser.Parse("CC000030"), ParseGearsColor));
            }
            catch (Exception e)
            {
                Logging.Error(e.ToString());
            }
            
            Instance = this;
        }

        private void UpdateToggleKeyBind(string binding)
        {
            RepairVision.Config.ToggleRepairVisionKeyBind = binding;
            RepairVision.Config.SaveToJson();
        }
        
        public void InitMod(IGearsMod modInstance)
        {
        }
        
        public void OnGlobalSettingsLoaded(IModGlobalSettings modSettings)
        {
            Logging.WriteLine("Loading RepairVision Gear Global Settings");

            try
            {
                IGlobalModSettingsTab general = modSettings.GetTab("General");
                General.BindSettings(general);
                
                IGlobalModSettingsTab colors = modSettings.GetTab("BlockColors");
                Colors.BindSettings(colors);
            }
            catch (Exception e)
            {
                Logging.Error(e.ToString());
                return;
            }

            RepairVision.Config.UpdateSettings();
        }

        public void OnWorldSettingsLoaded(IModWorldSettings worldSettings)
        {
            Logging.WriteLine("Loading RepairVision Gear World Settings");
            RepairVision.Config.UpdateSettings();
        }
    }
}