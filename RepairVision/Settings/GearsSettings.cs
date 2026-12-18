using System.Linq;
using GearsAPI.Attributes;
using GearsAPI.Settings;
using GearsAPI.Settings.Global;
using GearsAPI.Settings.World;
using InControl;
using UnityEngine;

namespace RepairVision
{
    public class GearsSettings : IGearsModApi
    {
        private static readonly RepairVisionActions _actions = RepairVisionActions.Instance;
        
        [SettingPlayerAction("General.General.ToggleRepairVision")]
        private static PlayerAction _toggleRepairVision => _actions.ToggleRepairVision;
        
        [SettingPlayerAction("General.General.ToggleTerrainBlocks")]
        private static PlayerAction _toggleTerrainBlocks => _actions.ToggleTerrainBlocks;

        public void InitMod(IGearsMod modInstance)
        {
            modInstance.GlobalSettings.BindSettingsClass(typeof(GearsSettings));
        }
        
        public void OnGlobalSettingsLoaded(IModGlobalSettings modSettings)
        {
            modSettings.SyncSettingsToClass(typeof(GearsSettings));
        }

        public void OnWorldSettingsLoaded(IModWorldSettings worldSettings)
        {
        }
        
        [SettingOnValueChanged("General.General.DamageThreshold")]
        private static void DamageThresholdChanged(IValueModSetting<float> setting, float newValue)
        {
            RepairVision.Config.DamageThreshold = newValue;
        }
        
        [SettingOnValueChanged("General.General.ScanRange")]
        private static void ScanRangeChanged(IValueModSetting<int> setting, int newValue)
        {
            RepairVision.Config.ScanRange = newValue;
        }
        
        [SettingOnValueChanged("BlockColors.Colors.DamageColorLight")]
        private static void DamageColorLightChanged(IValueModSetting<Color> setting, Color newValue)
        {
            RepairVision.Config.DamageColorLight = newValue;
        }
        
        [SettingOnValueChanged("BlockColors.Colors.DamageColorMedium")]
        private static void DamageColorMediumChanged(IValueModSetting<Color> setting, Color newValue)
        {
            RepairVision.Config.DamageColorMedium = newValue;
        }
        
        [SettingOnValueChanged("BlockColors.Colors.DamageColorCritical")]
        private static void DamageColorCriticalChanged(IValueModSetting<Color> setting, Color newValue)
        {
            RepairVision.Config.DamageColorCritical = newValue;
        }
        
        [SettingOnApplied("General.General.ToggleRepairVision")]
        [SettingOnApplied("General.General.ToggleTerrainBlocks")]
        [SettingOnApplied("General.General.DamageThreshold")]
        [SettingOnApplied("General.General.ScanRange")]
        [SettingOnApplied("BlockColors.Colors.DamageColorLight")]
        [SettingOnApplied("BlockColors.Colors.DamageColorMedium")]
        [SettingOnApplied("BlockColors.Colors.DamageColorCritical")]
        private static void OnApplied(IGlobalModSetting setting)
        {
            RepairVision.Config.ToggleRepairVisionKeyBind = _toggleRepairVision.Bindings.FirstOrDefault()?.GetBindingSourceString();
            RepairVision.Config.ToggleTerrainBlocksKeyBind = _toggleTerrainBlocks.Bindings.FirstOrDefault()?.GetBindingSourceString();
            RepairVision.Config.SaveToJson();
            RepairVision.Manager.RefreshBlocks();
        }
    }
}