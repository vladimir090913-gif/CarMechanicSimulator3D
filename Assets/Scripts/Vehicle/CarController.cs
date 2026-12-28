using UnityEngine;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Wheel colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Driving")]
        [SerializeField] private float motorTorque = 1600f;
        [SerializeField] private float brakeTorque = 3000f;
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float handbrakeTorque = 5000f;
        [SerializeField] private Transform frontLeftVisual;
        [SerializeField] private Transform frontRightVisual;
        [SerializeField] private Transform rearLeftVisual;
        [SerializeField] private Transform rearRightVisual;

        private float throttle;
        private float steering;
        private float brake;
        private bool handbrake;
        private DrivetrainSimulator drivetrain;
        private readonly float[] brakeHealthByWheel = { 1f, 1f, 1f, 1f };
        private readonly float[] suspensionHealthByWheel = { 1f, 1f, 1f, 1f };
        private readonly float[] tireHealthByWheel = { 1f, 1f, 1f, 1f };
        private readonly float[] brakeTemperatureByWheel = { 25f, 25f, 25f, 25f };
        public float MaximumBrakeTemperature => Mathf.Max(
            Mathf.Max(brakeTemperatureByWheel[0], brakeTemperatureByWheel[1]),
            Mathf.Max(brakeTemperatureByWheel[2], brakeTemperatureByWheel[3]));
        public float MaximumBrakeFadePercent => Mathf.Max(
            Mathf.Max(GetBrakeFade(0), GetBrakeFade(1)),
            Mathf.Max(GetBrakeFade(2), GetBrakeFade(3))) * 100f;
        public float GetBrakeTemperature(int wheelIndex) =>
            brakeTemperatureByWheel[Mathf.Clamp(wheelIndex, 0, 3)];
        public float GetBrakeFade(int wheelIndex) =>
            Mathf.Clamp01(Mathf.InverseLerp(180f, 480f, GetBrakeTemperature(wheelIndex))) * 0.72f;

        public float SpeedKmh => GetComponent<Rigidbody>().velocity.magnitude * 3.6f;
        public float SignedSpeedKmh => Vector3.Dot(GetComponent<Rigidbody>().velocity, transform.forward) * 3.6f;
        public float ThrottleInput => throttle;
        public float BrakeInput => brake;
        public float SteeringInput => steering;
        public bool HandbrakeInput => handbrake;

        public void ConfigureDrivetrain(DrivetrainSimulator simulator) => drivetrain = simulator;

        public void SetBrakeHealth(float health) => SetAllWheelHealth(brakeHealthByWheel, health);
        public void SetSuspensionHealth(float health) => SetAllWheelHealth(suspensionHealthByWheel, health);
        public void SetTireHealth(float health) => SetAllWheelHealth(tireHealthByWheel, health);

        public void SetBrakeHealth(float frontLeftHealth, float frontRightHealth, float rearLeftHealth, float rearRightHealth)
            => SetWheelHealth(brakeHealthByWheel, frontLeftHealth, frontRightHealth, rearLeftHealth, rearRightHealth);

        public void SetSuspensionHealth(float frontLeftHealth, float frontRightHealth, float rearLeftHealth, float rearRightHealth)
            => SetWheelHealth(suspensionHealthByWheel, frontLeftHealth, frontRightHealth, rearLeftHealth, rearRightHealth);

        public void SetTireHealth(float frontLeftHealth, float frontRightHealth, float rearLeftHealth, float rearRightHealth)
            => SetWheelHealth(tireHealthByWheel, frontLeftHealth, frontRightHealth, rearLeftHealth, rearRightHealth);

        private static void SetAllWheelHealth(float[] target, float health)
        {
            float value = Mathf.Clamp(health, 0f, 1.2f);
            for (int i = 0; i < target.Length; i++) target[i] = value;
        }

        private static void SetWheelHealth(float[] target, float frontLeftHealth, float frontRightHealth,
            float rearLeftHealth, float rearRightHealth)
        {
            target[0] = Mathf.Clamp(frontLeftHealth, 0f, 1.2f);
            target[1] = Mathf.Clamp(frontRightHealth, 0f, 1.2f);
            target[2] = Mathf.Clamp(rearLeftHealth, 0f, 1.2f);
            target[3] = Mathf.Clamp(rearRightHealth, 0f, 1.2f);
        }

        public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetBrake(float value) => brake = Mathf.Clamp01(value);
        public void SetHandbrake(bool value) => handbrake = value;

        private void FixedUpdate()
        {
            if (frontLeft == null || frontRight == null || rearLeft == null || rearRight == null)
                return;

            float speedSteeringFactor = Mathf.InverseLerp(0f, 150f, SpeedKmh);
            float steeringAtSpeed = Mathf.Lerp(1f, 0.48f, speedSteeringFactor);
            float frontSuspensionHealth = (suspensionHealthByWheel[0] + suspensionHealthByWheel[1]) * 0.5f;
            float suspensionSteering = 0.55f + Mathf.Min(1f, frontSuspensionHealth) * 0.45f +
                Mathf.Max(0f, frontSuspensionHealth - 1f) * 0.25f;
            frontLeft.steerAngle = steering * maxSteerAngle * steeringAtSpeed * suspensionSteering;
            frontRight.steerAngle = steering * maxSteerAngle * steeringAtSpeed * suspensionSteering;
            SetGrip(frontLeft, suspensionHealthByWheel[0] * tireHealthByWheel[0]);
            SetGrip(frontRight, suspensionHealthByWheel[1] * tireHealthByWheel[1]);
            SetGrip(rearLeft, suspensionHealthByWheel[2] * tireHealthByWheel[2]);
            SetGrip(rearRight, suspensionHealthByWheel[3] * tireHealthByWheel[3]);

            float gearMultiplier = drivetrain == null ? 1f : drivetrain.DriveTorqueMultiplier;
            float torque = throttle * motorTorque * gearMultiplier;
            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;

            UpdateBrakeTemperature(0, brake);
            UpdateBrakeTemperature(1, brake);
            UpdateBrakeTemperature(2, Mathf.Max(brake, handbrake ? 0.7f : 0f));
            UpdateBrakeTemperature(3, Mathf.Max(brake, handbrake ? 0.7f : 0f));
            frontLeft.brakeTorque = brake * brakeTorque * brakeHealthByWheel[0] * (1f - GetBrakeFade(0));
            frontRight.brakeTorque = brake * brakeTorque * brakeHealthByWheel[1] * (1f - GetBrakeFade(1));
            rearLeft.brakeTorque = (brake * brakeTorque + (handbrake ? handbrakeTorque : 0f)) *
                brakeHealthByWheel[2] * (1f - GetBrakeFade(2));
            rearRight.brakeTorque = (brake * brakeTorque + (handbrake ? handbrakeTorque : 0f)) *
                brakeHealthByWheel[3] * (1f - GetBrakeFade(3));

            UpdateWheelVisual(frontLeft, frontLeftVisual);
            UpdateWheelVisual(frontRight, frontRightVisual);
            UpdateWheelVisual(rearLeft, rearLeftVisual);
            UpdateWheelVisual(rearRight, rearRightVisual);
        }

        private void UpdateBrakeTemperature(int index, float brakeInput)
        {
            float speedFactor = Mathf.InverseLerp(10f, 150f, SpeedKmh);
            float heat = brakeInput * speedFactor * 95f;
            float cooling = Mathf.Lerp(5f, 24f, speedFactor);
            brakeTemperatureByWheel[index] = Mathf.Clamp(
                brakeTemperatureByWheel[index] + (heat - cooling) * Time.fixedDeltaTime,
                25f, 650f);
        }

        private static void SetGrip(WheelCollider wheel, float health)
        {
            WheelFrictionCurve forward = wheel.forwardFriction;
            WheelFrictionCurve sideways = wheel.sidewaysFriction;
            float safeGrip = health < 0.12f ? Mathf.Min(health, 0.08f) : health;
            forward.stiffness = Mathf.Clamp(safeGrip, 0.04f, 1.15f);
            sideways.stiffness = Mathf.Clamp(safeGrip, 0.04f, 1.15f);
            wheel.forwardFriction = forward;
            wheel.sidewaysFriction = sideways;
        }

        private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
        {
            if (wheel == null || visual == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }
    }
}