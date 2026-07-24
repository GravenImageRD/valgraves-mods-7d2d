using System;
using GearsAPI.Settings.Global;
using Newtonsoft.Json;
using RepairVision;
using UnityEngine;
using Valgraves.Common;
using XMLData.Parsers;

namespace RepairVision
{
    public interface ISetting
    {
        void Bind(IGlobalModSettingsCategory gearsCategory);
    }

    public class Setting<TDataType> : ISetting
    {
        private readonly TDataType _defaultValue;
        public string Name { get; }
        
        [JsonIgnore]
        public TDataType Value { get; set; }

        [JsonProperty("Value")]
        public virtual string AsString
        {
            get => Value.ToString();
            set => Value = (TDataType)Convert.ChangeType(value, typeof(TDataType));
        }
        
        public event Action<TDataType> OnChange;

        public Setting(string name, TDataType defaultValue = default, Action<TDataType> onChange = null)
        {
            Name = name;
            Value = _defaultValue = defaultValue;
            OnChange += onChange;
        }

        private void ValueChanged(IGlobalModSetting setting, string value)
        {
            if (value == null)
            {
                Logging.WriteLine($"{Name} received null value, using default: {_defaultValue}");
                OnChange?.Invoke(_defaultValue);
                return;
            }

            TDataType newValue;
            try
            {
                newValue = (TDataType)Convert.ChangeType(value, typeof(TDataType));
            }
            catch (Exception e)
            {
                Logging.Warning($"{Name} failed to parse '{value}' as {typeof(TDataType).Name}. Using default: {_defaultValue}. Error: {e.Message}");
                newValue = _defaultValue;
            }
            
            OnChange?.Invoke(newValue);
        }
        
        public void Bind(IGlobalModSettingsCategory gearsCategory)
        {
            IGlobalModSetting setting = gearsCategory.GetSetting(Name);
            if (setting == null)
            {
                Logging.Warning($"Setting '{Name}' not found in category '{gearsCategory.GetDisplayName()}'. Using default: {_defaultValue}");
                OnChange?.Invoke(_defaultValue);
                return;
            }

            Logging.WriteLine($"Binding Setting {Name} for Category {gearsCategory.GetDisplayName()}");
            setting.OnSettingChanged += ValueChanged;
            if (setting is IGlobalValueSetting gvs && !string.IsNullOrEmpty(gvs.CurrentValue))
            {
                Logging.WriteLine($"Setting '{Name}' initializing to '{gvs.CurrentValue}' during Gears binding..");
                ValueChanged(setting, gvs.CurrentValue);
            }
            else
            {
                Logging.WriteLine($"{Name} initialized: {_defaultValue}");
                OnChange?.Invoke(_defaultValue);
            }
        }
    }
}

public class ColorSetting : Setting<Color>
{
    public ColorSetting(string name, Color defaultValue = default, Action<Color> onChange = null) : base(name, defaultValue, onChange)
    {   
    }

    [JsonProperty("Value")]
    public override string AsString
    {
        get => ColorParser.Unparse(Value);
        set => Value = ColorParser.Parse(value);
    }
}