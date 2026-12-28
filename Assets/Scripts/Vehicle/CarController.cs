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
        private float brakeHealth = 1f;
        private float suspensionHealth = 1f;
        private float tireHealth = 1f;

        public float SpeedKmh => GetComponent<Rigidbody>().velocity.magnitude * 3.6f;
        public float SignedSpeedKmh => Vector3.Dot(GetComponent<Rigidbody>().velocity, transform.forward) * 3.6f;
        public float ThrottleInput => throttle;
        public float BrakeInput => brake;
        public float SteeringInput => steering;
        public bool HandbrakeInput => handbrake;

        public void ConfigureDrivetrain(DrivetrainSimulator simulator) => drivetrain = simulator;

        public void SetBrakeHealth(float health) => brakeHealth = Mathf.Clamp(health, 0f, 1.2f);
        public void SetSuspensionHealth(float health) => suspensionHealth = Mathf.Clamp(health, 0f, 1.2f);
        public void SetTireHealth(float health) => tireHealth = Mathf.Clamp(health, 0f, 1.2f);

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
            float suspensionSteering = 0.55f + Mathf.Min(1f, suspensionHealth) * 0.45f + Mathf.Max(0f, suspensionHealth - 1f) * 0.25f;
            frontLeft.steerAngle = steering * maxSteerAngle * steeringAtSpeed * suspensionSteering;
            frontRight.steerAngle = steering * maxSteerAngle * steeringAtSpeed * suspensionSteering;
            float combinedGrip = suspensionHealth * tireHealth;
            SetGrip(frontLeft, combinedGrip);
            SetGrip(frontRight, combinedGrip);
            SetGrip(rearLeft, combinedGrip);
            SetGrip(rearRight, combinedGrip);

            float gearMultiplier = drivetrain == null ? 1f : drivetrain.DriveTorqueMultiplier;
            float torque = throttle * motorTorque * gearMultiplier;
            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;

            float braking = brake * brakeTorque * brakeHealth;
            frontLeft.brakeTorque = braking;
            frontRight.brakeTorque = braking;
            rearLeft.brakeTorque = braking + (handbrake ? handbrakeTorque * brakeHealth : 0f);
            rearRight.brakeTorque = braking + (handbrake ? handbrakeTorque * brakeHealth : 0f);

            UpdateWheelVisual(frontLeft, frontLeftVisual);
            UpdateWheelVisual(frontRight, frontRightVisual);
            UpdateWheelVisual(rearLeft, rearLeftVisual);
            UpdateWheelVisual(rearRight, rearRightVisual);
        }

        private static void SetGrip(WheelCollider wheel, float health)
        {
            WheelFrictionCurve forward = wheel.forwardFriction;
            WheelFrictionCurve sideways = wheel.sidewaysFriction;
            forward.stiffness = Mathf.Clamp(0.55f + health * 0.45f, 0.55f, 1.15f);
            sideways.stiffness = Mathf.Clamp(0.5f + health * 0.5f, 0.5f, 1.15f);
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