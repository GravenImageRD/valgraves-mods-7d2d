using System;
using GearsAPI.Settings.Global;
using InControl;
using Newtonsoft.Json;
using UniLinq;
using Valgraves.Common;
using Valgraves.Common.Extensions;

namespace RepairVision
{
    public interface IHotKeyBinding
    {
        void Bind(IGlobalModSettingsCategory gearsCategory);
    }
    
    public class HotKeyBinding : IHotKeyBinding
    {
        private string _keyBind;
        private PlayerAction _action;
        
        public string Name { get; }

        public event Action<string> OnChange;

        [JsonProperty("KeyBind")]
        public string KeyBind
        {
            get => _keyBind;
            set
            {
                if (_action != null)
                {
                    Logging.Error($"Hotkey binding '{Name}' updating to '{value}'");
                    _action.ClearBindings();
                    _keyBind = value;
                    if (!string.IsNullOrEmpty(_keyBind))
                    {
                        _action.LoadKeyBinding(value.Split(new [] {' ', '+'}, StringSplitOptions.RemoveEmptyEntries));
                    }
                }
            }
        }

        public HotKeyBinding(string name, PlayerAction action, Action<string> onChange = null)
        {
            Name = name;
            _action = action;
            OnChange = onChange;
            action.OnBindingsChanged += ActionOnOnBindingsChanged;
        }

        private void ActionOnOnBindingsChanged()
        {
            if (_action.Bindings.Any())
            {
                BindingSource binding = _action.Bindings.FirstOrDefault();
                if (binding != null)
                {
                    _keyBind = binding.GetBindingSourceString();
                    OnChange?.Invoke(KeyBind);
                }
            }
        }

        public void Bind(IGlobalModSettingsCategory gearsCategory)
        {   
            IControlBindingSetting binding = gearsCategory.GetSetting(Name) as IControlBindingSetting;
            if (binding == null)
            {
                Logging.Warning($"HotKeyBinding '{Name}' not found in category '{gearsCategory.GetDisplayName()}', can't hook up binding.");
                return;
            }

            Logging.WriteLine($"Binding HotKeyBinding {Name} for Category {gearsCategory.GetDisplayName()}");
            binding.PlayerAction = _action;
        }
    }
}