using UnityEngine;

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