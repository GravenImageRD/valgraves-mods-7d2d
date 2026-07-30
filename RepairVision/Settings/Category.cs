using System;
using System.Collections.Generic;
using System.Linq;
using GearsAPI.Settings.Global;
using Newtonsoft.Json;
using Valgraves.Common;

namespace RepairVision
{
    public class Category
    {
        public string Name { get; }
        public IGlobalModSettingsCategory GearsCategory { get; set; } = null;
        public List<ISetting> Settings { get; } = new List<ISetting>();
        public List<IHotKeyBinding> Bindings { get; } = new List<IHotKeyBinding>();

        public Category(string name)
        {
            Name = name;
        }

        public TDataType GetSettingValue<TDataType>(string name)
        {
            Setting<TDataType> setting = (Setting<TDataType>)Settings.First(x => x.Name == name);
            return setting.Value;
        }

        public void BindSettings(IGlobalModSettingsTab gearsTab)
        {
            Logging.WriteLine($"Binding settings for Category {Name}");
            GearsCategory = gearsTab.GetCategory(Name);
            if (GearsCategory == null)
            {
                Logging.Error($"{gearsTab.GetDisplayName()} tab had no {Name} tab in Gears UI!");
                return;
            }

            foreach (var setting in Settings)
            {
                setting.Bind(GearsCategory);
            }

            foreach (var binding in Bindings)
            {
                binding.Bind(GearsCategory);
            }
        }
    }
}