using UnityEngine;

namespace CarMechanicSimulator3D.Simulation
{
    public class VehiclePartCondition : MonoBehaviour
    {
        public enum PartType
        {
            Engine, Clutch, Gearbox, Brakes, Suspension, Tires, Cooling, Lubrication, FuelSystem, Electrical, Exhaust
        }

        [SerializeField] private PartType partType;
        [SerializeField, Range(0f, 100f)] private float condition = 100f;
        [SerializeField, Min(0f)] private float wearPerSecond = 0.08f;

        public PartType Type => partType;
        public float Condition => condition;
        public int ReplacementCount { get; private set; }
        public int QualityLevel { get; private set; }
        public string QualityName => QualityLevel == 1 ? "SPORT" : QualityLevel == 2 ? "HEAVY DUTY" : "STANDARD";
        public float PerformanceMultiplier => QualityLevel == 1 ? 1.12f : QualityLevel == 2 ? 1.05f : 1f;
        private float DurabilityMultiplier => QualityLevel == 1 ? 0.85f : QualityLevel == 2 ? 1.35f : 1f;
        public bool IsInstalled { get; private set; } = true;
        public bool NeedsService => !IsInstalled || condition <= 35f;
        private Renderer[] cachedRenderers;
        private Collider[] cachedColliders;
        private bool technicalViewVisible;
        private string SaveKey => "CMS3D_Part_" + gameObject.name;

        public void Configure(PartType type, float initialCondition = 100f)
        {
            partType = type;
            condition = PlayerPrefs.GetFloat(SaveKey, Mathf.Clamp(initialCondition, 0f, 100f));
            ReplacementCount = PlayerPrefs.GetInt(SaveKey + "_Replacements", 0);
            QualityLevel = Mathf.Clamp(PlayerPrefs.GetInt(SaveKey + "_Quality", 0), 0, 2);
            IsInstalled = PlayerPrefs.GetInt(SaveKey + "_Installed", 1) == 1;
            cachedRenderers = GetComponentsInChildren<Renderer>(true);
            cachedColliders = GetComponentsInChildren<Collider>(true);
            ApplyInstalledVisuals();
        }

        public void ApplyStress(float stress)
        {
            if (!IsInstalled || stress <= 0f) return;
            condition = Mathf.Clamp(condition - stress * wearPerSecond / DurabilityMultiplier * Time.deltaTime, 0f, 100f);
        }

        public void Repair(float amount = 100f)
        {
            condition = Mathf.Clamp(condition + Mathf.Max(0f, amount), 0f, 100f);
            SaveState();
        }

        public void SetQualityLevel(int level)
        {
            QualityLevel = Mathf.Clamp(level, 0, 2);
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

        public void SetTechnicalViewVisible(bool visible)
        {
            technicalViewVisible = visible;
            ApplyInstalledVisuals();
        }

        private void ApplyInstalledVisuals()
        {
            bool visible = IsInstalled && technicalViewVisible;
            if (cachedRenderers != null)
                foreach (Renderer item in cachedRenderers)
                    if (item != null) item.enabled = visible;
            if (cachedColliders != null)
                foreach (Collider item in cachedColliders)
                    if (item != null) item.enabled = visible;
        }

        public void SaveState()
        {
            PlayerPrefs.SetFloat(SaveKey, condition);
            PlayerPrefs.SetInt(SaveKey + "_Replacements", ReplacementCount);
            PlayerPrefs.SetInt(SaveKey + "_Installed", IsInstalled ? 1 : 0);
            PlayerPrefs.SetInt(SaveKey + "_Quality", QualityLevel);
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
                case PartType.Tires: return "Обеспечивают сцепление с дорогой, торможение и передачу тяги.";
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
                    case PartType.Tires: return "Сцепление снижено, тормозной путь и риск скольжения увеличены.";
                    case PartType.Cooling: return "Температура двигателя может повышаться.";
                    case PartType.Lubrication: return "Растёт риск повышенного трения и перегрева.";
                    case PartType.FuelSystem: return "Возможны перебои подачи топлива.";
                    case PartType.Electrical: return "Стартер может вращаться медленно или двигатель не запустится.";
                    case PartType.Exhaust: return "Возможны повышенный шум и сопротивление выхлопа.";
                }
            }
            return "Симптомы: критическое состояние. Рекомендуется немедленный ремонт или замена.";
        }

        public string GetBehaviorAnalysis()
        {
            if (!IsInstalled)
                return "АНАЛИЗ: узел снят. Связанная система не может работать штатно. Установите исправный компонент.";

            string level = condition > 85f ? "Нормальная работа" :
                condition > 65f ? "Начальный износ" :
                condition > 35f ? "Заметная деградация" : "Критический износ";
            string effect;
            switch (partType)
            {
                case PartType.Engine:
                    effect = condition > 85f ? "Двигатель развивает мощность штатно." : condition > 65f ? "Возможны небольшая потеря мощности и рост расхода." : condition > 35f ? "Ускорение ухудшается, высокие обороты ускоряют износ." : "Мощность и допустимые обороты сильно ограничены; при критическом износе двигатель может заглохнуть.";
                    break;
                case PartType.Clutch:
                    effect = condition > 85f ? "Сцепление передаёт момент штатно." : condition > 65f ? "При резком разгоне возможна кратковременная пробуксовка." : condition > 35f ? "Под нагрузкой сцепление буксует, обороты растут быстрее скорости." : "Сильная пробуксовка: большая часть мощности теряется.";
                    break;
                case PartType.Gearbox:
                    effect = condition > 85f ? "Передачи передают момент штатно." : condition > 65f ? "Резкие переключения быстрее увеличивают износ КПП." : condition > 35f ? "Переключения замедлены; избегайте переключений под нагрузкой." : "КПП может отказывать при переключении под нагрузкой.";
                    break;
                case PartType.Brakes:
                    effect = condition > 85f ? "Торможение штатное." : condition > 65f ? "Эффективность немного снижена." : condition > 35f ? "Тормозной путь увеличен." : "Тормозное усилие критически снижено.";
                    break;
                case PartType.Suspension:
                    effect = condition > 85f ? "Подвеска удерживает контакт колеса с дорогой." : condition > 65f ? "На неровностях устойчивость снижена." : condition > 35f ? "Управляемость и сцепление заметно ухудшены." : "Колесо плохо удерживает контакт с дорогой.";
                    break;
                case PartType.Tires:
                    effect = condition > 85f ? "Протектор и сцепление в хорошем состоянии." : condition > 65f ? "Сцепление немного снижено, особенно на мокрой дороге." : condition > 35f ? "Ускорение, торможение и повороты становятся менее стабильными." : "Критически изношенная шина почти не обеспечивает безопасного сцепления.";
                    break;
                case PartType.Cooling:
                    effect = condition > 85f ? "Охлаждение работает штатно." : condition > 65f ? "Запас охлаждения снижен под нагрузкой." : condition > 35f ? "Температура быстрее растёт; снизьте обороты и проверьте радиатор." : "Риск перегрева критический: прекратите нагрузку и дайте мотору остыть.";
                    break;
                case PartType.Lubrication:
                    effect = condition > 85f ? "Смазка защищает трущиеся поверхности." : condition > 65f ? "Защитная способность снижена." : condition > 35f ? "Трение и нагрев растут." : "Недостаточная смазка угрожает двигателю.";
                    break;
                case PartType.FuelSystem:
                    effect = condition > 85f ? "Подача топлива стабильна." : condition > 65f ? "Подача менее стабильна под нагрузкой." : condition > 35f ? "Падает отдача двигателя и растёт расход." : "Подача топлива критически нарушена, двигатель может заглохнуть.";
                    break;
                case PartType.Exhaust:
                    effect = condition > 85f ? "Выхлоп свободно отводит газы." : condition > 65f ? "Сопротивление выхлопа немного выросло." : condition > 35f ? "Противодавление снижает мощность двигателя." : "Сильное ограничение выхлопа заметно душит двигатель.";
                    break;
                case PartType.Electrical:
                    effect = condition > 85f ? "Электросистема обеспечивает нормальный запуск." : condition > 65f ? "Запас энергии снижен." : condition > 35f ? "Запуск двигателя становится ненадёжным." : "Электропитания может не хватить для запуска.";
                    break;
                default:
                    effect = condition > 85f ? "Компонент работает штатно." : condition > 65f ? "Износ пока незначительно влияет на систему." : condition > 35f ? "Возможны шум и снижение эффективности." : "Критический износ нарушает работу связанной системы.";
                    break;
            }
            string advice = condition <= 35f ? "Снизить нагрузку и срочно обслужить узел." :
                condition <= 65f ? "Избегать высоких оборотов и резких манёвров." :
                condition <= 85f ? "Следить за состоянием и планировать обслуживание." :
                "Штатный режим допустим.";
            return "АНАЛИЗ: " + level + " (" + condition.ToString("0") + "%).\n" + effect + "\nРекомендация: " + advice;
        }

        public string GetStatus()
        {
            string state = !IsInstalled ? "снята" : condition > 75f ? "исправна" : condition > 35f ? "изношена" : "требует ремонта";
            string replacementInfo = ReplacementCount > 0 ? $"; заменена {ReplacementCount} раз" : string.Empty;
            return $"{partType}: {condition:0}% — {state} | {QualityName}{replacementInfo}";
        }
    }
}