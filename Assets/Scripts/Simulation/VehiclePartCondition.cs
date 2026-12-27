using UnityEngine;

namespace CarMechanicSimulator3D.Simulation
{
    public class VehiclePartCondition : MonoBehaviour
    {
        public enum PartType
        {
            Engine, Clutch, Gearbox, Brakes, Suspension, Cooling, Lubrication, FuelSystem, Electrical, Exhaust
        }

        [SerializeField] private PartType partType;
        [SerializeField, Range(0f, 100f)] private float condition = 100f;
        [SerializeField, Min(0f)] private float wearPerSecond = 0.02f;

        public PartType Type => partType;
        public float Condition => condition;
        public int ReplacementCount { get; private set; }
        public bool IsInstalled { get; private set; } = true;
        public bool NeedsService => !IsInstalled || condition <= 35f;
        private Renderer[] cachedRenderers;
        private Collider[] cachedColliders;
        private string SaveKey => "CMS3D_Part_" + gameObject.name;

        public void Configure(PartType type, float initialCondition = 100f)
        {
            partType = type;
            condition = PlayerPrefs.GetFloat(SaveKey, Mathf.Clamp(initialCondition, 0f, 100f));
            ReplacementCount = PlayerPrefs.GetInt(SaveKey + "_Replacements", 0);
            IsInstalled = PlayerPrefs.GetInt(SaveKey + "_Installed", 1) == 1;
            cachedRenderers = GetComponentsInChildren<Renderer>(true);
            cachedColliders = GetComponentsInChildren<Collider>(true);
            ApplyInstalledVisuals();
        }

        public void ApplyStress(float stress)
        {
            if (!IsInstalled || stress <= 0f) return;
            condition = Mathf.Clamp(condition - stress * wearPerSecond * Time.deltaTime, 0f, 100f);
        }

        public void Repair(float amount = 100f)
        {
            condition = Mathf.Clamp(condition + Mathf.Max(0f, amount), 0f, 100f);
            SaveState();
        }

        public void Replace()
        {
            condition = 100f;
            IsInstalled = true;
            ReplacementCount++;
            ApplyInstalledVisuals();
            SaveState();
        }

        public void Remove()
        {
            IsInstalled = false;
            ApplyInstalledVisuals();
            SaveState();
        }

        public void Install()
        {
            Replace();
        }

        private void ApplyInstalledVisuals()
        {
            if (cachedRenderers != null)
                foreach (Renderer item in cachedRenderers)
                    if (item != null) item.enabled = IsInstalled;
            if (cachedColliders != null)
                foreach (Collider item in cachedColliders)
                    if (item != null) item.enabled = IsInstalled;
        }

        public void SaveState()
        {
            PlayerPrefs.SetFloat(SaveKey, condition);
            PlayerPrefs.SetInt(SaveKey + "_Replacements", ReplacementCount);
            PlayerPrefs.SetInt(SaveKey + "_Installed", IsInstalled ? 1 : 0);
        }

        public string GetTechnicalDescription()
        {
            switch (partType)
            {
                case PartType.Engine: return "Преобразует энергию топлива в механическую мощность.";
                case PartType.Clutch: return "Плавно соединяет двигатель с коробкой передач.";
                case PartType.Gearbox: return "Меняет передаточное отношение и тягу на колёсах.";
                case PartType.Brakes: return "Создаёт тормозное усилие для остановки автомобиля.";
                case PartType.Suspension: return "Удерживает контакт колёс с дорогой и стабилизирует кузов.";
                case PartType.Cooling: return "Отводит тепло и защищает двигатель от перегрева.";
                case PartType.Lubrication: return "Снижает трение и износ движущихся деталей.";
                case PartType.FuelSystem: return "Подаёт топливо к двигателю.";
                case PartType.Electrical: return "Питает стартер и бортовые электрические системы автомобиля.";
                case PartType.Exhaust: return "Отводит выхлопные газы от двигателя.";
                default: return "Узел автомобиля.";
            }
        }

        public string GetFailureSymptoms()
        {
            if (!IsInstalled) return "Симптомы: компонент снят. Система не может работать штатно до установки детали.";
            if (condition > 75f) return "Симптомы: узел работает в нормальном диапазоне.";
            if (condition > 35f)
            {
                switch (partType)
                {
                    case PartType.Engine: return "Возможны потеря мощности и нестабильная работа.";
                    case PartType.Clutch: return "Возможна пробуксовка и ухудшение передачи тяги.";
                    case PartType.Gearbox: return "Возможны задержки и ухудшение переключения.";
                    case PartType.Brakes: return "Тормозной путь может увеличиться.";
                    case PartType.Suspension: return "Возможны ухудшение устойчивости и сцепления.";
                    case PartType.Cooling: return "Температура двигателя может повышаться.";
                    case PartType.Lubrication: return "Растёт риск повышенного трения и перегрева.";
                    case PartType.FuelSystem: return "Возможны перебои подачи топлива.";
                    case PartType.Electrical: return "Стартер может вращаться медленно или двигатель не запустится.";
                    case PartType.Exhaust: return "Возможны повышенный шум и сопротивление выхлопа.";
                }
            }
            return "Симптомы: критическое состояние. Рекомендуется немедленный ремонт или замена.";
        }

        public string GetStatus()
        {
            string state = !IsInstalled ? "снята" : condition > 75f ? "исправна" : condition > 35f ? "изношена" : "требует ремонта";
            string replacementInfo = ReplacementCount > 0 ? $"; заменена {ReplacementCount} раз" : string.Empty;
            return $"{partType}: {condition:0}% — {state}{replacementInfo}";
        }
    }
}