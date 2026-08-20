using UnityEngine;
using Valgraves.Common;

namespace RepairVision.Objects
{
    public class RepairVisionBlock
    {
        public RepairVisionBlock(GameObject gameObject, Vector3i position)
        {
            GameObject = gameObject;
            Position = position;
            Renderers = gameObject.GetComponentsInChildren<MeshRenderer>();
        }
        
        public GameObject GameObject { get; set; }
        public Vector3i Position { get; set; }
        public MeshRenderer[] Renderers { get; set; }

        public void Update(float hpPercent)
        {
            if (hpPercent > RepairVision.Config.DamageThreshold)
            {
                GameObject.SetActive(false);
                return;
            }
            
            GameObject.SetActive(true);
            var blockColor = RepairVision.Config.GetDamageColor(hpPercent);
            foreach (var renderer in Renderers)
            {
                foreach (var material in renderer.materials)
                {
                    material.SetColor("_Color", blockColor);
                }
            }
        }
    }
}