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
        [SerializeField] private float brakeStressWhileBraking = 1f;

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
                    case VehiclePartCondition.PartType.Gearbox:
                        part.ApplyStress(rpmFactor * 0.35f);
                        break;
                    case VehiclePartCondition.PartType.Brakes:
                        part.ApplyStress((car == null ? 0f : car.BrakeInput) * brakeStressWhileBraking);
                        break;
                }
            }

            if (car != null)
            {
                foreach (VehiclePartCondition part in parts)
                {
                    if (part != null && part.Type == VehiclePartCondition.PartType.Brakes)
                    {
                        car.SetBrakeHealth(part.Condition / 100f);
                        break;
                    }
                }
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

        public void RepairAll()
        {
            if (parts == null) return;
            foreach (VehiclePartCondition part in parts)
                if (part != null) part.Repair();
            SaveAllParts();
        }
    }
}