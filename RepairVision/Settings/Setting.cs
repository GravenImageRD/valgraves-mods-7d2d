using System;
using GearsAPI.Settings.Global;
using UnityEngine;
using Valgraves.Common;

namespace RepairVision
{
    public interface ISetting
    {
        string Name { get; }
        void Bind(IGlobalModSettingsCategory gearsCategory);
    }

    public class Setting<TDataType> : ISetting
    {
        private Func<string, TDataType> _converter;
        private readonly TDataType _defaultValue;
        public string Name { get; }
        public TDataType Value { get; set; }
        
        public Setting(string name, TDataType defaultValue = default, Func<string, TDataType> converter = null)
        {
            Name = name;
            Value = _defaultValue = defaultValue;
            _converter = converter;
        }

        private void ValueChanged(IGlobalModSetting setting, string value)
        {
            if (value == null)
            {
                return;
            }
            
            TDataType newValue;
            try
            {
                newValue = _converter != null ? _converter(value) : (TDataType)Convert.ChangeType(value, typeof(TDataType));
            }
            catch (Exception e)
            {
                Logging.Warning($"{Name} failed to parse '{value}' as {typeof(TDataType).Name}. Using default: {_defaultValue}. Error: {e.Message}");
                newValue = _defaultValue;
            }
            
            Value = newValue;
            RepairVision.Config.UpdateSettings();
        }
        
        public void Bind(IGlobalModSettingsCategory gearsCategory)
        {
            IGlobalModSetting setting = gearsCategory.GetSetting(Name);
            if (setting == null)
            {
                Logging.Error($"No Gears setting found for '{Name}'");
                return;
            }

            Logging.WriteLine($"Binding Setting {Name} for Category {gearsCategory.GetDisplayName()}");
            setting.OnSettingChanged += ValueChanged;
            if (setting is IGlobalValueSetting valueSetting)
            {
                SetInitialValue(valueSetting);
            }
            else if (setting is IColorSelectorGlobalSetting colorSetting)
            {
                SetInitialValue(colorSetting);
            }
            else
            {
                Logging.Error($"Gears setting '{Name}' type could not be identified");
            }
        }

        private void SetInitialValue(IGlobalValueSetting setting)
        {
            if (!string.IsNullOrEmpty(setting.CurrentValue))
            {
                Logging.WriteLine($"Setting '{Name}' initializing to '{setting.CurrentValue}' during Gears binding..");
                ValueChanged(setting, setting.CurrentValue);
            }
            else
            {
                Logging.Error($"Gears setting '{Name}' has no current value");
            }
        }

        private void SetInitialValue(IColorSelectorGlobalSetting setting)
        {
            ValueChanged(setting, $"{setting.CurrentColor.r * 255},{setting.CurrentColor.g * 255},{setting.CurrentColor.b * 255}");
        }
    }
}