using UnityEngine;
using Valgraves.Common;

namespace RepairVision.Objects
{
    public class RepairVisionBlock
    {
        private float _currentHp;
        
        public RepairVisionBlock(GameObject gameObject, Vector3i position, bool isTerrain = false)
        {
            GameObject = gameObject;
            Position = position;
            Renderers = gameObject.GetComponentsInChildren<MeshRenderer>();
            IsTerrain = isTerrain;
        }
        
        public GameObject GameObject { get; set; }
        public Vector3i Position { get; set; }
        public MeshRenderer[] Renderers { get; set; }
        public bool IsTerrain { get; set; }

        public void Refresh()
        {
            Update(_currentHp);
        }
        
        public void Update(float hpPercent)
        {
            _currentHp = hpPercent;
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