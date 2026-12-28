using UnityEngine;
using CarMechanicSimulator3D.Vehicle;

namespace CarMechanicSimulator3D.Simulation
{
    public class VehicleWearManager : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private DrivetrainSimulator drivetrain;
        [SerializeField] private VehiclePartCondition[] parts;

        [Header("Stress settings")]
        [SerializeField] private float engineStressAtHighRpm = 1.5f;
        [SerializeField] private float coolingStressAtHighRpm = 0.7f;
        [SerializeField] private float suspensionStressAtSpeed = 0.15f;
        [SerializeField] private float brakeStressWhileBraking = 0.12f;

        public VehiclePartCondition[] Parts => parts;
        private float saveTimer;

        public void Configure(CarController vehicle, DrivetrainSimulator simulator, VehiclePartCondition[] vehicleParts)
        {
            car = vehicle;
            drivetrain = simulator;
            parts = vehicleParts;
        }

        private void Update()
        {
            if (parts == null || parts.Length == 0) return;

            saveTimer += Time.unscaledDeltaTime;
            if (saveTimer >= 8f)
            {
                SaveAllParts();
                saveTimer = 0f;
            }

            float rpmFactor = drivetrain == null ? 0f : Mathf.InverseLerp(2500f, 6000f, drivetrain.EngineRpm);
            float speedFactor = car == null ? 0f : Mathf.InverseLerp(40f, 160f, car.SpeedKmh);

            foreach (VehiclePartCondition part in parts)
            {
                if (part == null) continue;

                switch (part.Type)
                {
                    case VehiclePartCondition.PartType.Engine:
                    {
                        float luggingStress = drivetrain != null && car != null &&
                            car.ThrottleInput > 0.7f && drivetrain.EngineRpm < 1700f ? 0.8f : 0f;
                        float heatStress = drivetrain == null ? 0f : Mathf.InverseLerp(95f, 125f, drivetrain.EngineTemperature) * 2.4f;
                        part.ApplyStress(rpmFactor * engineStressAtHighRpm + heatStress + luggingStress);
                        break;
                    }
                    case VehiclePartCondition.PartType.Cooling:
                    {
                        float heatStress = drivetrain == null ? 0f : Mathf.InverseLerp(90f, 120f, drivetrain.EngineTemperature) * 1.1f;
                        part.ApplyStress(rpmFactor * coolingStressAtHighRpm + heatStress);
                        break;
                    }
                    case VehiclePartCondition.PartType.Suspension:
                        float corneringStress = car == null ? 0f : Mathf.Abs(car.SteeringInput) * speedFactor * 0.08f;
                        part.ApplyStress(speedFactor * suspensionStressAtSpeed + corneringStress);
                        break;
                    case VehiclePartCondition.PartType.Tires:
                    {
                        float corneringLoad = car == null ? 0f : Mathf.Abs(car.SteeringInput) * speedFactor;
                        float tireStress = speedFactor * (0.035f + corneringLoad * 0.12f +
                            (car == null ? 0f : car.BrakeInput * 0.04f));
                        part.ApplyStress(tireStress);
                        break;
                    }
                    case VehiclePartCondition.PartType.Gearbox:
                    {
                        float highLoadStress = car != null && car.ThrottleInput > 0.75f ? 0.18f : 0f;
                        part.ApplyStress(rpmFactor * 0.35f + highLoadStress);
                        break;
                    }
                    case VehiclePartCondition.PartType.Clutch:
                    {
                        float pedal = drivetrain == null ? 0f : drivetrain.ClutchPedal;
                        float throttleLoad = car == null ? 0f : car.ThrottleInput;
                        float slippingLoad = throttleLoad * Mathf.Clamp01(1f - Mathf.Abs(pedal - 0.45f) * 2f);
                        part.ApplyStress(pedal * 0.12f + slippingLoad * 0.42f + throttleLoad * 0.025f);
                        break;
                    }
                    case VehiclePartCondition.PartType.Lubrication:
                        part.ApplyStress(rpmFactor * 0.22f);
                        break;
                    case VehiclePartCondition.PartType.FuelSystem:
                        part.ApplyStress(rpmFactor * 0.06f);
                        break;
                    case VehiclePartCondition.PartType.Exhaust:
                        part.ApplyStress(rpmFactor * 0.04f);
                        break;
                    case VehiclePartCondition.PartType.Electrical:
                        part.ApplyStress(drivetrain != null && drivetrain.EngineRunning ? 0.004f : 0.001f);
                        break;
                    case VehiclePartCondition.PartType.Brakes:
                        float brakeInput = car == null ? 0f : Mathf.Max(car.BrakeInput, car.HandbrakeInput ? 0.7f : 0f);
                        float brakeHeatStress = car == null ? 0f :
                            Mathf.InverseLerp(180f, 420f, car.MaximumBrakeTemperature) * 0.45f;
                        part.ApplyStress(brakeInput * brakeStressWhileBraking + brakeHeatStress);
                        break;
                }
            }

            float engineHealth = 1f;
            float gearboxHealth = 1f;
            float coolingHealth = 1f;
            float clutchHealth = 1f;
            float lubricationHealth = 1f;
            float fuelHealth = 1f;
            float electricalHealth = 1f;
            float exhaustHealth = 1f;

            float[] brakeSums = new float[4];
            float[] suspensionSums = new float[4];
            float[] tireSums = new float[4];
            int[] brakeCounts = new int[4];
            int[] suspensionCounts = new int[4];
            int[] tireCounts = new int[4];

            foreach (VehiclePartCondition part in parts)
            {
                if (part == null) continue;
                float health = part.IsInstalled
                    ? part.Condition / 100f * part.PerformanceMultiplier
                    : 0f;

                switch (part.Type)
                {
                    case VehiclePartCondition.PartType.Engine:
                        engineHealth = Mathf.Min(engineHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Gearbox:
                        gearboxHealth = Mathf.Min(gearboxHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Cooling:
                        coolingHealth = Mathf.Min(coolingHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Clutch:
                        clutchHealth = Mathf.Min(clutchHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Lubrication:
                        lubricationHealth = Mathf.Min(lubricationHealth, health);
                        break;
                    case VehiclePartCondition.PartType.FuelSystem:
                        fuelHealth = Mathf.Min(fuelHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Electrical:
                        electricalHealth = Mathf.Min(electricalHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Exhaust:
                        exhaustHealth = Mathf.Min(exhaustHealth, health);
                        break;
                    case VehiclePartCondition.PartType.Brakes:
                    case VehiclePartCondition.PartType.Suspension:
                    case VehiclePartCondition.PartType.Tires:
                    {
                        int wheelIndex = GetWheelIndex(part.name);
                        if (wheelIndex < 0) break;

                        if (part.Type == VehiclePartCondition.PartType.Brakes)
                        {
                            brakeSums[wheelIndex] += health;
                            brakeCounts[wheelIndex]++;
                        }
                        else if (part.Type == VehiclePartCondition.PartType.Suspension)
                        {
                            suspensionSums[wheelIndex] += health;
                            suspensionCounts[wheelIndex]++;
                        }
                        else
                        {
                            tireSums[wheelIndex] += health;
                            tireCounts[wheelIndex]++;
                        }
                        break;
                    }
                }
            }

            float[] brakeHealth = AverageWheelHealth(brakeSums, brakeCounts);
            float[] suspensionHealth = AverageWheelHealth(suspensionSums, suspensionCounts);
            float[] tireHealth = AverageWheelHealth(tireSums, tireCounts);

            if (drivetrain != null)
                drivetrain.SetMechanicalHealth(
                    engineHealth,
                    gearboxHealth, coolingHealth, clutchHealth, electricalHealth,
                    lubricationHealth, fuelHealth, exhaustHealth);

            if (car != null)
            {
                car.SetBrakeHealth(brakeHealth[0], brakeHealth[1], brakeHealth[2], brakeHealth[3]);
                car.SetSuspensionHealth(suspensionHealth[0], suspensionHealth[1], suspensionHealth[2], suspensionHealth[3]);
                car.SetTireHealth(tireHealth[0], tireHealth[1], tireHealth[2], tireHealth[3]);
            }
        }

        private static int GetWheelIndex(string partName)
        {
            if (string.IsNullOrEmpty(partName)) return -1;
            int separator = partName.LastIndexOf(' ');
            if (separator < 0 || separator >= partName.Length - 1) return -1;
            if (!int.TryParse(partName.Substring(separator + 1), out int wheelNumber)) return -1;
            return wheelNumber >= 1 && wheelNumber <= 4 ? wheelNumber - 1 : -1;
        }

        private static float[] AverageWheelHealth(float[] sums, int[] counts)
        {
            float[] result = { 1f, 1f, 1f, 1f };
            for (int i = 0; i < result.Length; i++)
                if (counts[i] > 0) result[i] = sums[i] / counts[i];
            return result;
        }

        public void SaveAllParts()
        {
            if (parts == null) return;
            foreach (VehiclePartCondition part in parts)
                if (part != null) part.SaveState();
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveAllParts();
        }

        private void OnApplicationQuit() => SaveAllParts();
    }
}
