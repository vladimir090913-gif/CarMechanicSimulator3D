using UnityEngine;

namespace CarMechanicSimulator3D.Simulation
{
    public class VehiclePartCondition : MonoBehaviour
    {
        public enum PartType
        {
            Engine, Clutch, Gearbox, Brakes, Suspension, Cooling, Lubrication, FuelSystem, Exhaust
        }

        [SerializeField] private PartType partType;
        [SerializeField, Range(0f, 100f)] private float condition = 100f;
        [SerializeField, Min(0f)] private float wearPerSecond = 0.02f;

        public PartType Type => partType;
        public float Condition => condition;
        public bool NeedsService => condition <= 35f;
        private string SaveKey => "CMS3D_Part_" + gameObject.name;

        public void Configure(PartType type, float initialCondition = 100f)
        {
            partType = type;
            condition = PlayerPrefs.GetFloat(SaveKey, Mathf.Clamp(initialCondition, 0f, 100f));
        }

        public void ApplyStress(float stress)
        {
            if (stress <= 0f) return;
            condition = Mathf.Clamp(condition - stress * wearPerSecond * Time.deltaTime, 0f, 100f);
        }

        public void Repair(float amount = 100f)
        {
            condition = Mathf.Clamp(condition + Mathf.Max(0f, amount), 0f, 100f);
            SaveState();
        }

        public void SaveState() => PlayerPrefs.SetFloat(SaveKey, condition);

        public string GetStatus()
        {
            string state = condition > 75f ? "исправна" : condition > 35f ? "изношена" : "требует ремонта";
            return $"{partType}: {condition:0}% — {state}";
        }
    }
}