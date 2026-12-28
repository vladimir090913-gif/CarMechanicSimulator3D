using UnityEngine;
using CarMechanicSimulator3D.Vehicle;

namespace CarMechanicSimulator3D.Simulation
{
    public class DrivetrainSimulator : MonoBehaviour
    {
        [Header("Vehicle link")]
        [SerializeField] private CarController carController;

        [Header("Engine")]
        [SerializeField] private float idleRpm = 850f;
        [SerializeField] private float redlineRpm = 6500f;
        [SerializeField] private float maxEngineWear = 100f;
        [SerializeField] private float fuelCapacity = 55f;
        [SerializeField] private float fuelConsumptionAtLoad = 0.006f;
        [SerializeField] private float overheatLimit = 125f;
        [SerializeField] private float enginePowerMultiplier = 1f;
        [SerializeField] private float fuelConsumptionMultiplier = 1f;
        private int enginePreset;
        private int gearboxPreset;

        public string EnginePresetName => enginePreset == 1 ? "SPORT" : enginePreset == 2 ? "ECONOMY" : "STANDARD";
        public string GearboxPresetName => gearboxPreset == 1 ? "SPORT" : gearboxPreset == 2 ? "SHORT RATIO" : "STREET";

        [Header("Transmission")]
        [SerializeField] private float[] gearRatios = { -3.2f, 0f, 3.4f, 2.1f, 1.4f, 1f, 0.8f, 0.65f };
        [SerializeField] private float finalDrive = 3.9f;
        [SerializeField] private int gearIndex = 2;
        [SerializeField] private bool automaticTransmission;
        [SerializeField] private bool engineRunning = true;

        [Header("Wear rates")]
        [SerializeField] private float engineWearAtRedline = 0.025f;
        [SerializeField] private float clutchWearPerShift = 0.08f;
        [SerializeField] private float gearboxWearAtBadShift = 0.04f;

        public bool IsAutomatic => automaticTransmission;
        public bool EngineRunning => engineRunning;
        public float EngineRpm { get; private set; }
        public float EngineTemperature { get; private set; } = 90f;
        public float FuelLiters { get; private set; } = 42f;
        public float FuelCapacity => fuelCapacity;
        public float FuelPercent => fuelCapacity <= 0f ? 0f : Mathf.Clamp01(FuelLiters / fuelCapacity) * 100f;
        public float EngineWear { get; private set; }
        public float ClutchWear { get; private set; }
        public float GearboxWear { get; private set; }
        public int CurrentGear => gearIndex - 1;
        public float ClutchPedal => clutchPedal;
        public float EngineHealth => 1f - Mathf.Clamp01(EngineWear / Mathf.Max(1f, maxEngineWear));
        public float EngineWearPercent => Mathf.Clamp01(EngineWear / Mathf.Max(1f, maxEngineWear)) * 100f;
        public bool IsOverheating => EngineTemperature >= 100f;
        public string EngineTemperatureStatus => EngineTemperature >= overheatLimit ? "ПЕРЕГРЕВ — двигатель остановлен" : EngineTemperature >= 110f ? "КРИТИЧЕСКАЯ ТЕМПЕРАТУРА" : EngineTemperature >= 100f ? "ПОВЫШЕННАЯ ТЕМПЕРАТУРА" : EngineTemperature >= 90f ? "рабочая температура высокая" : "температура в норме";
        private float EffectiveRedlineRpm => redlineRpm * Mathf.Lerp(0.62f, 1f, EngineHealth);
        public float FuelSystemHealth => fuelPartHealth;
        public float LubricationHealth => lubricationPartHealth;
        public float ExhaustHealth => exhaustPartHealth;
        public float CoolingHealth => coolingPartHealth;
        public float ElectricalHealth => electricalPartHealth;
        public float GearboxHealth => gearboxPartHealth;
        public float ClutchHealth => clutchPartHealth;
        public float ClutchSlipPercent => Mathf.Clamp01(
            ((1f - clutchPartHealth) * 0.75f + Mathf.Clamp01(ClutchWear / 100f) * 0.25f) *
            Mathf.Clamp01(throttle * 1.4f)) * 100f;
        public string GearLabel => CurrentGear < 0 ? "R" : CurrentGear == 0 ? "N" : CurrentGear.ToString();

        public float DriveTorqueMultiplier
        {
            get
            {
                if (gearRatios == null || gearRatios.Length == 0 || !engineRunning || FuelLiters <= 0.02f)
                    return 0f;

                float selected = gearRatios[Mathf.Clamp(gearIndex, 0, gearRatios.Length - 1)];
                if (Mathf.Abs(selected) < 0.001f) return 0f;

                float firstGear = Mathf.Abs(gearRatios.Length > 2 ? gearRatios[2] : 1f);
                if (firstGear <= 0.001f) return 0f;

                float engineHealth = EngineHealth;
                float clutchHealth = 1f - Mathf.Clamp01(ClutchWear / 100f) * 0.55f;
                float gearboxHealth = 1f - Mathf.Clamp01(GearboxWear / 100f) * 0.4f;
                float effectiveRedline = EffectiveRedlineRpm;
                float revLimiter = EngineRpm > effectiveRedline * 0.94f
                    ? Mathf.Lerp(1f, 0.25f, Mathf.InverseLerp(effectiveRedline * 0.94f, effectiveRedline, EngineRpm))
                    : 1f;

                return selected / firstGear * enginePowerMultiplier * engineHealth * clutchHealth * gearboxHealth *
                    enginePartHealth * gearboxPartHealth * clutchPartHealth * (1f - ClutchSlipPercent / 100f) *
                    fuelPartHealth * Mathf.Lerp(0.72f, 1f, exhaustPartHealth) *
                    Mathf.Lerp(1f, 0.55f, Mathf.InverseLerp(100f, overheatLimit, EngineTemperature)) *
                    (1f - clutchPedal) * revLimiter;
            }
        }

        private float throttle;
        private float vehicleSpeedKmh;
        private float shiftCooldown;
        private float clutchPedal;
        private float enginePartHealth = 1f;
        private float gearboxPartHealth = 1f;
        private float clutchPartHealth = 1f;
        private float coolingPartHealth = 1f;
        private float electricalPartHealth = 1f;
        private float lubricationPartHealth = 1f;
        private float fuelPartHealth = 1f;
        private float exhaustPartHealth = 1f;
        private float saveTimer;
        private const string SavePrefix = "CMS3D_Drivetrain_";

        public void Configure(CarController controller)
        {
            carController = controller;
            EngineWear = PlayerPrefs.GetFloat(SavePrefix + "EngineWear", 0f);
            ClutchWear = PlayerPrefs.GetFloat(SavePrefix + "ClutchWear", 0f);
            GearboxWear = PlayerPrefs.GetFloat(SavePrefix + "GearboxWear", 0f);
            gearIndex = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Gear", gearIndex), 0,
                gearRatios == null || gearRatios.Length == 0 ? 0 : gearRatios.Length - 1);
            automaticTransmission = PlayerPrefs.GetInt(SavePrefix + "Automatic", 0) == 1;
            FuelLiters = Mathf.Clamp(PlayerPrefs.GetFloat(SavePrefix + "FuelLiters", 42f), 0f, fuelCapacity);
            engineRunning = PlayerPrefs.GetInt(SavePrefix + "EngineRunning", 1) == 1 && FuelLiters > 0.02f;
            enginePreset = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "EnginePreset", 0), 0, 2);
            gearboxPreset = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "GearboxPreset", 0), 0, 2);
            ApplyEnginePresetInternal(enginePreset);
            ApplyGearboxPresetInternal(gearboxPreset);
            EngineRpm = engineRunning ? idleRpm : 0f;
        }

        public void SaveState()
        {
            PlayerPrefs.SetFloat(SavePrefix + "EngineWear", EngineWear);
            PlayerPrefs.SetFloat(SavePrefix + "ClutchWear", ClutchWear);
            PlayerPrefs.SetFloat(SavePrefix + "GearboxWear", GearboxWear);
            PlayerPrefs.SetInt(SavePrefix + "Gear", gearIndex);
            PlayerPrefs.SetInt(SavePrefix + "Automatic", automaticTransmission ? 1 : 0);
            PlayerPrefs.SetFloat(SavePrefix + "FuelLiters", FuelLiters);
            PlayerPrefs.SetInt(SavePrefix + "EngineRunning", engineRunning ? 1 : 0);
            PlayerPrefs.SetInt(SavePrefix + "EnginePreset", enginePreset);
            PlayerPrefs.SetInt(SavePrefix + "GearboxPreset", gearboxPreset);
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveState();
        }

        private void OnApplicationQuit() => SaveState();

        public void SetInputs(float throttleInput, float speedKmh)
        {
            throttle = Mathf.Clamp01(throttleInput);
            vehicleSpeedKmh = speedKmh;
        }

        public void ShiftUp()
        {
            automaticTransmission = false;
            ChangeGear(1, false);
        }

        public void ShiftDown()
        {
            automaticTransmission = false;
            ChangeGear(-1, false);
        }

        public void ToggleAutomatic()
        {
            automaticTransmission = !automaticTransmission;
            if (automaticTransmission && gearIndex == 0) gearIndex = 1;
            SaveState();
        }

        public void SetAutomatic(bool enabled)
        {
            automaticTransmission = enabled;
            SaveState();
        }

        public void SetEnginePreset(int preset)
        {
            enginePreset = Mathf.Clamp(preset, 0, 2);
            ApplyEnginePresetInternal(enginePreset);
            SaveState();
        }

        public void SetGearboxPreset(int preset)
        {
            gearboxPreset = Mathf.Clamp(preset, 0, 2);
            ApplyGearboxPresetInternal(gearboxPreset);
            gearIndex = Mathf.Clamp(gearIndex, 0, gearRatios.Length - 1);
            SaveState();
        }

        private void ApplyEnginePresetInternal(int preset)
        {
            switch (preset)
            {
                case 1: redlineRpm = 7600f; enginePowerMultiplier = 1.18f; fuelConsumptionMultiplier = 1.2f; break;
                case 2: redlineRpm = 5400f; enginePowerMultiplier = 0.94f; fuelConsumptionMultiplier = 0.72f; break;
                default: redlineRpm = 6500f; enginePowerMultiplier = 1f; fuelConsumptionMultiplier = 1f; break;
            }
        }

        private void ApplyGearboxPresetInternal(int preset)
        {
            switch (preset)
            {
                case 1: gearRatios = new float[] { -3.1f, 0f, 3.0f, 2.15f, 1.55f, 1.2f, 0.95f, 0.78f }; finalDrive = 4.1f; break;
                case 2: gearRatios = new float[] { -3.6f, 0f, 3.8f, 2.55f, 1.8f, 1.3f, 1f, 0.8f }; finalDrive = 4.35f; break;
                default: gearRatios = new float[] { -3.2f, 0f, 3.4f, 2.1f, 1.4f, 1f, 0.8f, 0.65f }; finalDrive = 3.9f; break;
            }
        }

        public void SetClutch(float value) => clutchPedal = Mathf.Clamp01(value);
        public void ToggleEngine() => SetEngineRunning(!engineRunning);

        public void SetEngineRunning(bool running)
        {
            if (running && FuelLiters <= 0.02f) return;
            if (running && electricalPartHealth <= 0.1f) return;
            if (running && fuelPartHealth <= 0.05f) return;
            if (running && lubricationPartHealth <= 0.05f) return;
            if (running && EngineHealth <= 0.03f) return;
            if (running && EngineTemperature >= 110f) return;

            engineRunning = running;
            if (!engineRunning) throttle = 0f;
            else EngineRpm = idleRpm;
            SaveState();
        }

        public void Refuel(float liters)
        {
            FuelLiters = Mathf.Clamp(FuelLiters + Mathf.Max(0f, liters), 0f, fuelCapacity);
            SaveState();
        }

        public void SetMechanicalHealth(float engineCondition, float gearboxCondition,
            float coolingCondition, float clutchCondition, float electricalCondition,
            float lubricationCondition, float fuelCondition, float exhaustCondition)
        {
            enginePartHealth = Mathf.Clamp(engineCondition, 0f, 1.2f);
            gearboxPartHealth = Mathf.Clamp(gearboxCondition, 0f, 1.2f);
            coolingPartHealth = Mathf.Clamp(coolingCondition, 0f, 1.2f);
            clutchPartHealth = Mathf.Clamp(clutchCondition, 0f, 1.2f);
            electricalPartHealth = Mathf.Clamp01(electricalCondition);
            lubricationPartHealth = Mathf.Clamp01(lubricationCondition);
            fuelPartHealth = Mathf.Clamp01(fuelCondition);
            exhaustPartHealth = Mathf.Clamp01(exhaustCondition);
        }

        private void ChangeGear(int direction, bool automaticShift)
        {
            if (gearRatios == null || gearRatios.Length == 0) return;
            int next = Mathf.Clamp(gearIndex + direction, 0, gearRatios.Length - 1);
            if (next == gearIndex) return;

            int currentDriveDirection = gearIndex == 0 ? -1 : gearIndex >= 2 ? 1 : 0;
            int nextDriveDirection = next == 0 ? -1 : next >= 2 ? 1 : 0;
            if (currentDriveDirection != 0 && nextDriveDirection != 0 &&
                currentDriveDirection != nextDriveDirection && Mathf.Abs(vehicleSpeedKmh) > 5f)
                return;
            if (nextDriveDirection < 0 && vehicleSpeedKmh > 5f) return;
            if (nextDriveDirection > 0 && vehicleSpeedKmh < -5f) return;

            bool gearboxShiftFault = gearboxPartHealth < 0.18f &&
                (throttle > 0.55f || clutchPedal < 0.35f);
            if (gearboxShiftFault)
            {
                GearboxWear = Mathf.Clamp(GearboxWear + gearboxWearAtBadShift * 3f, 0f, 100f);
                ClutchWear = Mathf.Clamp(ClutchWear + clutchWearPerShift * 0.2f, 0f, 100f);
                SaveState();
                return;
            }

            float rpmBefore = EngineRpm;
            float targetRatio = Mathf.Abs(gearRatios[next] * finalDrive);
            float estimatedRpm = Mathf.Abs(vehicleSpeedKmh) * targetRatio * 7.4f;
            bool harshDownshift = !automaticShift && next < gearIndex &&
                estimatedRpm > EffectiveRedlineRpm * 1.08f;
            if (harshDownshift)
            {
                GearboxWear = Mathf.Clamp(GearboxWear + gearboxWearAtBadShift * 8f, 0f, 100f);
                ClutchWear = Mathf.Clamp(ClutchWear + clutchWearPerShift * 0.5f, 0f, 100f);
                SaveState();
                return;
            }

            gearIndex = next;
            float gearboxDelayMultiplier = Mathf.Lerp(1f, 2.8f, 1f - Mathf.Clamp01(gearboxPartHealth));
            shiftCooldown = (automaticShift ? 0.35f : 0.25f) * gearboxDelayMultiplier;

            float clutchFactor = clutchPedal > 0.5f ? 0.25f : 1.5f;
            ClutchWear = Mathf.Clamp(ClutchWear +
                (automaticShift ? clutchWearPerShift * 0.15f : clutchWearPerShift * clutchFactor), 0f, 100f);

            if (!automaticShift && clutchPedal < 0.5f)
            {
                GearboxWear = Mathf.Clamp(GearboxWear + gearboxWearAtBadShift * 2f, 0f, 100f);
                if (rpmBefore > redlineRpm * 0.75f)
                    GearboxWear = Mathf.Clamp(GearboxWear + gearboxWearAtBadShift * 4f, 0f, 100f);
            }

            SaveState();
        }

        private void Update()
        {
            if (carController != null)
            {
                throttle = carController.ThrottleInput;
                vehicleSpeedKmh = carController.SignedSpeedKmh;
            }

            saveTimer += Time.unscaledDeltaTime;
            if (saveTimer >= 8f)
            {
                SaveState();
                saveTimer = 0f;
            }

            if (enginePartHealth <= 0.01f && engineRunning)
            {
                engineRunning = false;
                throttle = 0f;
                SaveState();
            }

            if (!engineRunning)
            {
                EngineRpm = Mathf.MoveTowards(EngineRpm, 0f, redlineRpm * Time.deltaTime * 2f);
                EngineTemperature = Mathf.MoveTowards(EngineTemperature, 20f, Time.deltaTime * 1.5f);
                return;
            }

            float ratio = gearRatios == null || gearRatios.Length == 0 ? 0f :
                Mathf.Abs(gearRatios[Mathf.Clamp(gearIndex, 0, gearRatios.Length - 1)] * finalDrive);
            float coupledRpm = Mathf.Max(idleRpm, Mathf.Abs(vehicleSpeedKmh) * ratio * 7.4f);
            float effectiveIdleRpm = Mathf.Lerp(idleRpm * 0.82f, idleRpm, EngineHealth);
            float effectiveRedline = EffectiveRedlineRpm;
            float freeRpm = Mathf.Lerp(effectiveIdleRpm, effectiveRedline, throttle);
            float clutchCoupling = (1f - clutchPedal) * Mathf.Lerp(0.25f, 1f, clutchPartHealth);
            float coupling = gearIndex == 1 ? 0f : clutchCoupling;
            float fuelDelivery = Mathf.Lerp(0.45f, 1f, fuelPartHealth);
            float targetRpm = Mathf.Lerp(freeRpm * fuelDelivery, coupledRpm, coupling);
            EngineRpm = Mathf.Clamp(Mathf.Lerp(EngineRpm <= 0f ? effectiveIdleRpm : EngineRpm,
                targetRpm, Time.deltaTime * 4f), effectiveIdleRpm, effectiveRedline);

            float rpmLoad = Mathf.InverseLerp(idleRpm, redlineRpm, EngineRpm);
            float fuelUse = (0.0002f + throttle * fuelConsumptionAtLoad * fuelConsumptionMultiplier *
                (0.35f + rpmLoad) * Mathf.Lerp(1.35f, 1f, fuelPartHealth)) * Time.deltaTime;
            FuelLiters = Mathf.Max(0f, FuelLiters - fuelUse);

            float engineLoadHeat = throttle * 12f + rpmLoad * 35f;
            float targetTemperature = 70f + engineLoadHeat +
                (1f - coolingPartHealth) * 45f + (1f - lubricationPartHealth) * 35f;
            float temperatureRate = targetTemperature > EngineTemperature ? 0.018f : 0.045f;
            float idleCoolingBonus = throttle < 0.08f ? 0.35f : 0f;
            EngineTemperature = Mathf.Lerp(EngineTemperature, targetTemperature,
                Time.deltaTime * (temperatureRate + idleCoolingBonus));

            shiftCooldown = Mathf.Max(0f, shiftCooldown - Time.deltaTime);
            if (EngineRpm > EffectiveRedlineRpm * 0.92f)
                EngineWear = Mathf.Clamp(EngineWear + engineWearAtRedline * Time.deltaTime, 0f, maxEngineWear);

            if (coolingPartHealth < 0.5f && EngineRpm > 2500f)
                EngineWear = Mathf.Clamp(EngineWear +
                    (1f - coolingPartHealth) * 0.08f * Time.deltaTime, 0f, maxEngineWear);

            if (lubricationPartHealth < 0.75f)
                EngineWear = Mathf.Clamp(EngineWear +
                    (1f - lubricationPartHealth) * 0.22f * Time.deltaTime, 0f, maxEngineWear);

            if (lubricationPartHealth <= 0.02f)
            {
                engineRunning = false;
                throttle = 0f;
                SaveState();
                return;
            }

            if (FuelLiters <= 0.02f)
            {
                FuelLiters = 0f;
                engineRunning = false;
                SaveState();
                return;
            }

            if (EngineTemperature > 100f)
            {
                float overheatingDamage = Mathf.InverseLerp(100f, overheatLimit, EngineTemperature);
                EngineWear = Mathf.Clamp(EngineWear +
                    (EngineTemperature - 100f) * 0.0035f * (1f + overheatingDamage * 2f) * Time.deltaTime,
                    0f, maxEngineWear);
            }

            if (EngineHealth <= 0.03f)
            {
                engineRunning = false;
                throttle = 0f;
                SaveState();
                return;
            }

            if (EngineTemperature >= overheatLimit)
            {
                engineRunning = false;
                throttle = 0f;
                SaveState();
                return;
            }

            if (automaticTransmission && shiftCooldown <= 0f)
            {
                if (gearIndex == 1 && throttle > 0.05f)
                    ChangeGear(1, true);
                else if (gearIndex >= 2 && gearIndex < gearRatios.Length - 1 &&
                    EngineRpm > redlineRpm * 0.84f)
                    ChangeGear(1, true);
                else if (gearIndex > 2 && EngineRpm < idleRpm * 1.65f &&
                    Mathf.Abs(vehicleSpeedKmh) > 8f)
                    ChangeGear(-1, true);
            }
        }

        public string GetDrivetrainStatus()
        {
            return $"Двигатель: {(engineRunning ? "работает" : "выключен")}, {EngineRpm:0} об/мин, предел {EffectiveRedlineRpm:0} об/мин, ресурс {100f - EngineWear:0.0}%\n" +
                   $"Температура: {EngineTemperature:0}°C — {EngineTemperatureStatus}\n" +
                   $"Аккумулятор: {electricalPartHealth * 100f:0}% | топливная система: {fuelPartHealth * 100f:0}%\n" +
                   $"Смазка: {lubricationPartHealth * 100f:0}% | выхлоп: {exhaustPartHealth * 100f:0}%\n" +
                   $"Сцепление: износ {ClutchWear:0.0}% | пробуксовка {ClutchSlipPercent:0}%\n" +
                   $"КПП: износ {GearboxWear:0.0}% | состояние {gearboxPartHealth * 100f:0}%\n" +
                   $"Топливо: {FuelLiters:0.0} / {fuelCapacity:0.0} л\n" +
                   $"Передача: {GearLabel} | режим: {(automaticTransmission ? "автомат" : "механика")}\n" +
                   $"Комплектация: {EnginePresetName} / {GearboxPresetName}\n" +
                   $"Отдача момента: {Mathf.Abs(DriveTorqueMultiplier) * 100f:0}%";
        }
    }
}