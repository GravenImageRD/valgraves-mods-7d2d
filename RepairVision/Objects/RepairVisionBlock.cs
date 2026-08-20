using UnityEngine;
using Valgraves.Common;

namespace RepairVision.Objects
{
    public class RepairVisionBlock
    {
        public GameObject GameObject { get; set; }
        public Vector3i Position { get; set; }

        public void Update(float hpPercent)
        {
            if (hpPercent > RepairVision.Config.DamageThreshold)
            {
                GameObject.SetActive(false);
                return;
            }
            
            GameObject.SetActive(true);
            var blockColor = RepairVision.Config.GetDamageColor(hpPercent);
            foreach (var renderer in GameObject.GetComponentsInChildren<MeshRenderer>())
            {
                foreach (var material in renderer.materials)
                {
                    material.SetColor("_Color", blockColor);
                }
            }
        }
    }
}