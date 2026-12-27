using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Vehicle;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class VehicleDashboard : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private DrivetrainSimulator drivetrain;
        [SerializeField] private Text speedText;
        [SerializeField] private Text rpmText;
        [SerializeField] private Text gearText;

        private void Update()
        {
            if (car != null && speedText != null)
                speedText.text = Mathf.RoundToInt(car.SpeedKmh) + " км/ч";

            if (drivetrain != null)
            {
                if (rpmText != null) rpmText.text = Mathf.RoundToInt(drivetrain.EngineRpm) + " об/мин";
                if (gearText != null)
                {
                    int gear = drivetrain.CurrentGear;
                    gearText.text = gear < 0 ? "R" : gear == 0 ? "N" : gear.ToString();
                }
            }
        }
    }
}