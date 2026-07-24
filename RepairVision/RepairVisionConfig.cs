using UnityEngine;
using Valgraves.Common;

namespace RepairVision
{
    public class RepairVisionConfig : ValgravesConfig<RepairVisionConfig>
    {
        public string ToggleRepairVisionKeyBind { get; set; }
        public float DamageThreshold { get; set; }
        public Color DamageColorLight { get; set; }
        public Color DamageColorMedium { get; set; } 
        public Color DamageColorCritical { get; set; } 
        public int ScanRange { get; set; } = 25;
        public float MsPerFrame { get; set; } = 1f;

        public void UpdateSettings(Settings settings)
        {
            Logging.WriteLine($"Updating RepairVisionConfig from Gears Settings");
            Logging.WriteLine($"> DamageThreshold = {DamageThreshold}");
            Logging.WriteLine($"> DamageColorLight = {DamageColorLight}");
            Logging.WriteLine($"> DamageColorMedium = {DamageColorMedium}");
            Logging.WriteLine($"> DamageColorCritical = {DamageColorCritical}");
            Logging.WriteLine($"> ScanRange = {ScanRange}");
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