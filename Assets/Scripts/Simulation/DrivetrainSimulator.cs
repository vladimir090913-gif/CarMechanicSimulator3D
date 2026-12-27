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
        [SerializeField] private float maxEngineWear = 100f;\n        [SerializeField] private float fuelCapacity = 55f;\n        [SerializeField] private float fuelConsumptionAtLoad = 0.006f;

        [Header("Transmission")]
        [SerializeField] private float[] gearRatios = { -3.2f, 0f, 3.4f, 2.1f, 1.4f, 1f, 0.8f, 0.65f };
        [SerializeField] private float finalDrive = 3.9f;
        [SerializeField] private int gearIndex = 2;
        [SerializeField] private bool automaticTransmission;

        public bool IsAutomatic => automaticTransmission;

        [Header("Wear rates per second")]
        [SerializeField] private float engineWearAtRedline = 0.025f;
        [SerializeField] private float clutchWearPerShift = 0.08f;
        [SerializeField] private float gearboxWearAtBadShift = 0.04f;

        public float EngineRpm { get; private set; }
        public float EngineTemperature { get; private set; } = 90f;\n        public float FuelLiters { get; private set; } = 42f;\n        public float FuelCapacity => fuelCapacity;\n        public float FuelPercent => fuelCapacity <= 0f ? 0f : Mathf.Clamp01(FuelLiters / fuelCapacity) * 100f;
        public float EngineWear { get; private set; }
        public float ClutchWear { get; private set; }
        public float GearboxWear { get; private set; }
        public int CurrentGear => gearIndex - 1;
        public float DriveTorqueMultiplier
        {
            get
            {
                float firstGear = Mathf.Abs(gearRatios.Length > 2 ? gearRatios[2] : 1f);
                float selected = gearRatios[Mathf.Clamp(gearIndex, 0, gearRatios.Length - 1)];
                if (firstGear <= 0.001f) return 0f;
                float engineHealth = 1f - Mathf.Clamp01(EngineWear / maxEngineWear);
                float clutchHealth = 1f - Mathf.Clamp01(ClutchWear / 100f) * 0.55f;
                float gearboxHealth = 1f - Mathf.Clamp01(GearboxWear / 100f) * 0.4f;
                return selected / firstGear * engineHealth * clutchHealth * gearboxHealth * enginePartHealth * gearboxPartHealth * clutchPartHealth * (1f - clutchPedal) * (FuelLiters > 0.02f ? 1f : 0f);
            }
        }
        public float EngineHealth => 1f - Mathf.Clamp01(EngineWear / maxEngineWear);
        public float ClutchPedal => clutchPedal;

        private float throttle;
        private float vehicleSpeedKmh;
        private float shiftCooldown;
        private float clutchPedal;
        private float enginePartHealth = 1f;
        private float gearboxPartHealth = 1f;
        private float clutchPartHealth = 1f;
        private float coolingPartHealth = 1f;
        private float saveTimer;
        private const string SavePrefix = "CMS3D_Drivetrain_";

        public void Configure(CarController controller)
        {
            carController = controller;
            EngineWear = PlayerPrefs.GetFloat(SavePrefix + "EngineWear", 0f);
            ClutchWear = PlayerPrefs.GetFloat(SavePrefix + "ClutchWear", 0f);
            GearboxWear = PlayerPrefs.GetFloat(SavePrefix + "GearboxWear", 0f);
            gearIndex = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Gear", gearIndex), 0, gearRatios.Length - 1);
            automaticTransmission = PlayerPrefs.GetInt(SavePrefix + "Automatic", 0) == 1;\n            FuelLiters = Mathf.Clamp(PlayerPrefs.GetFloat(SavePrefix + "FuelLiters", 42f), 0f, fuelCapacity);
        }

        public void SaveState()
        {
            PlayerPrefs.SetFloat(SavePrefix + "EngineWear", EngineWear);
            PlayerPrefs.SetFloat(SavePrefix + "ClutchWear", ClutchWear);
            PlayerPrefs.SetFloat(SavePrefix + "GearboxWear", GearboxWear);
            PlayerPrefs.SetInt(SavePrefix + "Gear", gearIndex);
            PlayerPrefs.SetInt(SavePrefix + "Automatic", automaticTransmission ? 1 : 0);\n            PlayerPrefs.SetFloat(SavePrefix + "FuelLiters", FuelLiters);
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
            vehicleSpeedKmh = Mathf.Max(0f, speedKmh);
        }

        public void ShiftUp() { automaticTransmission = false; ChangeGear(1, false); }
        public void ShiftDown() { automaticTransmission = false; ChangeGear(-1, false); }
        public void ToggleAutomatic()
        {
            automaticTransmission = !automaticTransmission;
            if (automaticTransmission && gearIndex == 0) gearIndex = 1;
            SaveState();
        }
        public void SetAutomatic(bool enabled) => automaticTransmission = enabled;
        public void SetClutch(float value) => clutchPedal = Mathf.Clamp01(value);\n\n        public void Refuel(float liters)\n        {\n            FuelLiters = Mathf.Clamp(FuelLiters + Mathf.Max(0f, liters), 0f, fuelCapacity);\n            SaveState();\n        }

        public void SetMechanicalHealth(float engineCondition, float gearboxCondition, float coolingCondition, float clutchCondition)
        {
            enginePartHealth = Mathf.Clamp01(engineCondition);
            gearboxPartHealth = Mathf.Clamp01(gearboxCondition);
            coolingPartHealth = Mathf.Clamp01(coolingCondition);
            clutchPartHealth = Mathf.Clamp01(clutchCondition);
        }

        private void ChangeGear(int direction, bool automaticShift = false)
        {
            int next = Mathf.Clamp(gearIndex + direction, 0, gearRatios.Length - 1);
            if (next == gearIndex) return;

            float rpmBefore = EngineRpm;
            gearIndex = next;
            shiftCooldown = 0.25f;
            float shiftWear = automaticShift ? clutchWearPerShift * 0.15f : clutchWearPerShift * (clutchPedal > 0.5f ? 0.25f : 1.5f);
            ClutchWear = Mathf.Clamp(ClutchWear + shiftWear, 0f, 100f);

            if (rpmBefore > redlineRpm * 0.85f)
                GearboxWear = Mathf.Clamp(GearboxWear + gearboxWearAtBadShift, 0f, 100f);
            SaveState();
        }

        private void Update()
        {
            if (carController != null)
            {
                throttle = carController.ThrottleInput;
                vehicleSpeedKmh = carController.SpeedKmh;
            }

            saveTimer += Time.unscaledDeltaTime;
            if (saveTimer >= 8f) { SaveState(); saveTimer = 0f; }

            float ratio = Mathf.Abs(gearRatios[Mathf.Clamp(gearIndex, 0, gearRatios.Length - 1)] * finalDrive);
            float speedRpm = vehicleSpeedKmh * ratio * 7.4f;
            float targetRpm = Mathf.Lerp(idleRpm, redlineRpm, throttle);
            if (gearIndex != 1 && ratio > 0.01f && vehicleSpeedKmh > 1f)
                targetRpm = Mathf.Max(idleRpm, speedRpm);
            EngineRpm = Mathf.Clamp(Mathf.Lerp(EngineRpm == 0f ? idleRpm : EngineRpm, targetRpm, Time.deltaTime * 4f), idleRpm, redlineRpm);
            float rpmLoad = Mathf.InverseLerp(idleRpm, redlineRpm, EngineRpm);\n            float fuelUse = (0.0002f + throttle * fuelConsumptionAtLoad * (0.35f + rpmLoad)) * Time.deltaTime;\n            FuelLiters = Mathf.Max(0f, FuelLiters - fuelUse);
            float targetTemperature = 70f + rpmLoad * 35f + (1f - coolingPartHealth) * 45f;
            EngineTemperature = Mathf.Lerp(EngineTemperature, targetTemperature, Time.deltaTime * 0.02f);

            shiftCooldown = Mathf.Max(0f, shiftCooldown - Time.deltaTime);
            if (EngineRpm > redlineRpm * 0.92f)
                EngineWear = Mathf.Clamp(EngineWear + engineWearAtRedline * Time.deltaTime, 0f, maxEngineWear);
            if (coolingPartHealth < 0.5f && EngineRpm > 2500f)
                EngineWear = Mathf.Clamp(EngineWear + (1f - coolingPartHealth) * 0.08f * Time.deltaTime, 0f, maxEngineWear);
            if (FuelLiters <= 0.02f) throttle = 0f;\n            if (EngineTemperature > 110f)
                EngineWear = Mathf.Clamp(EngineWear + (EngineTemperature - 110f) * 0.0015f * Time.deltaTime, 0f, maxEngineWear);

            if (automaticTransmission && shiftCooldown <= 0f)
            {
                if (gearIndex == 1 && throttle > 0.05f)
                    ChangeGear(1, true);
                else if (gearIndex >= 2 && gearIndex < gearRatios.Length - 1 && EngineRpm > redlineRpm * 0.84f)
                    ChangeGear(1, true);
                else if (gearIndex > 2 && EngineRpm < idleRpm * 1.65f && vehicleSpeedKmh > 8f)
                    ChangeGear(-1, true);
            }
        }

        public string GetDrivetrainStatus()
        {
            return $"Двигатель: {EngineRpm:0} об/мин, температура {EngineTemperature:0}°C, ресурс {100f - EngineWear:0.0}%\n" +
                   $"Сцепление: износ {ClutchWear:0.0}%\n" +
                   $"КПП: износ {GearboxWear:0.0}%\\n" +\n                   $"Топливо: {FuelLiters:0.0} / {fuelCapacity:0.0} л";
        }
    }
}