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
                        part.ApplyStress(rpmFactor * engineStressAtHighRpm);
                        break;
                    case VehiclePartCondition.PartType.Cooling:
                        part.ApplyStress(rpmFactor * coolingStressAtHighRpm);
                        break;
                    case VehiclePartCondition.PartType.Suspension:
                        part.ApplyStress(speedFactor * suspensionStressAtSpeed);
                        break;
                    case VehiclePartCondition.PartType.Tires:
                    {
                        float tireStress = speedFactor * (0.035f + (car == null ? 0f : Mathf.Abs(car.SteeringInput) * 0.06f));
                        part.ApplyStress(tireStress);
                        break;
                    }
                    case VehiclePartCondition.PartType.Gearbox:
                        part.ApplyStress(rpmFactor * 0.35f);
                        break;
                    case VehiclePartCondition.PartType.Clutch:
                        part.ApplyStress((drivetrain == null ? 0f : drivetrain.ClutchPedal) * 0.5f +
                            (car == null ? 0f : car.ThrottleInput) * 0.025f);
                        break;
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
                        part.ApplyStress((car == null ? 0f : Mathf.Max(car.BrakeInput, car.HandbrakeInput ? 0.7f : 0f)) * brakeStressWhileBraking);
                        break;
                }
            }

            float engineHealth = 1f;
            float gearboxHealth = 1f;
            float coolingHealth = 1f;
            float clutchHealth = 1f;
            float engineQualitySum = 0f;
            int enginePartCount = 0;
            float gearboxQualitySum = 0f;
            int gearboxPartCount = 0;
            float coolingQualitySum = 0f;
            int coolingPartCount = 0;
            float clutchQualitySum = 0f;
            int clutchPartCount = 0;
            float suspensionHealth = 1f;
            float suspensionHealthSum = 0f;
            int suspensionPartCount = 0;
            float tireHealthSum = 0f;
            int tirePartCount = 0;
            float lubricationHealth = 1f;
            float fuelHealth = 1f;
            float electricalHealth = 1f;
            if (parts != null)
            {
                foreach (VehiclePartCondition part in parts)
                {
                    if (part == null) continue;
                    float conditionHealth = part.IsInstalled ? part.Condition / 100f : 0f;
                    float health = conditionHealth * part.PerformanceMultiplier;
                    switch (part.Type)
                    {
                        case VehiclePartCondition.PartType.Engine:
                            engineHealth = Mathf.Min(engineHealth, conditionHealth);
                            engineQualitySum += part.PerformanceMultiplier;
                            enginePartCount++;
                            break;
                        case VehiclePartCondition.PartType.Gearbox:
                            gearboxHealth = Mathf.Min(gearboxHealth, conditionHealth);
                            gearboxQualitySum += part.PerformanceMultiplier;
                            gearboxPartCount++;
                            break;
                        case VehiclePartCondition.PartType.Cooling:
                            coolingHealth = Mathf.Min(coolingHealth, conditionHealth);
                            coolingQualitySum += part.PerformanceMultiplier;
                            coolingPartCount++;
                            break;
                        case VehiclePartCondition.PartType.Clutch:
                            clutchHealth = Mathf.Min(clutchHealth, conditionHealth);
                            clutchQualitySum += part.PerformanceMultiplier;
                            clutchPartCount++;
                            break;
                        case VehiclePartCondition.PartType.Lubrication: lubricationHealth = Mathf.Min(lubricationHealth, health); break;
                        case VehiclePartCondition.PartType.FuelSystem: fuelHealth = Mathf.Min(fuelHealth, health); break;
                        case VehiclePartCondition.PartType.Electrical: electricalHealth = Mathf.Min(electricalHealth, health); break;
                        case VehiclePartCondition.PartType.Suspension:
                            suspensionHealthSum += health;
                            suspensionPartCount++;
                            break;
                        case VehiclePartCondition.PartType.Tires:
                            tireHealthSum += health;
                            tirePartCount++;
                            break;
                    }
                }
            }
            if (suspensionPartCount > 0) suspensionHealth = suspensionHealthSum / suspensionPartCount;
            float tireHealth = tirePartCount > 0 ? tireHealthSum / tirePartCount : 1f;
            float engineQuality = enginePartCount > 0 ? engineQualitySum / enginePartCount : 1f;
            float gearboxQuality = gearboxPartCount > 0 ? gearboxQualitySum / gearboxPartCount : 1f;
            float coolingQuality = coolingPartCount > 0 ? coolingQualitySum / coolingPartCount : 1f;
            float clutchQuality = clutchPartCount > 0 ? clutchQualitySum / clutchPartCount : 1f;
            if (drivetrain != null)
                drivetrain.SetMechanicalHealth(Mathf.Min(engineHealth, Mathf.Min(lubricationHealth, fuelHealth)) * engineQuality,
                    gearboxHealth * gearboxQuality, coolingHealth * coolingQuality, clutchHealth * clutchQuality, electricalHealth);
            if (car != null)
            {
                car.SetSuspensionHealth(suspensionHealth);
                car.SetTireHealth(tireHealth);
                float brakeHealthSum = 0f;
                int brakePartCount = 0;
                foreach (VehiclePartCondition part in parts)
                {
                    if (part == null || part.Type != VehiclePartCondition.PartType.Brakes) continue;
                    brakeHealthSum += part.IsInstalled ? part.Condition / 100f * part.PerformanceMultiplier : 0f;
                    brakePartCount++;
                }
                if (brakePartCount > 0) car.SetBrakeHealth(brakeHealthSum / brakePartCount);
            }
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