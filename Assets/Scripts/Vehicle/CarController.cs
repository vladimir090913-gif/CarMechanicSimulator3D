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

        public float SpeedKmh => GetComponent<Rigidbody>().velocity.magnitude * 3.6f;
        public float ThrottleInput => throttle;
        public float BrakeInput => brake;

        public void ConfigureDrivetrain(DrivetrainSimulator simulator) => drivetrain = simulator;

        public void SetBrakeHealth(float health) => brakeHealth = Mathf.Clamp01(health);

        public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetBrake(float value) => brake = Mathf.Clamp01(value);
        public void SetHandbrake(bool value) => handbrake = value;

        private void FixedUpdate()
        {
            if (frontLeft == null || frontRight == null || rearLeft == null || rearRight == null)
                return;

            frontLeft.steerAngle = steering * maxSteerAngle;
            frontRight.steerAngle = steering * maxSteerAngle;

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

        private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
        {
            if (wheel == null || visual == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }
    }
}