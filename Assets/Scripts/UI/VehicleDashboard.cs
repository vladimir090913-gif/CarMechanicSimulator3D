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
        [SerializeField] private Text temperatureText;

        public void Configure(CarController vehicle, DrivetrainSimulator simulator, Text speed, Text rpm, Text gear, Text temperature)
        {
            car = vehicle;
            drivetrain = simulator;
            speedText = speed;
            rpmText = rpm;
            gearText = gear;
            temperatureText = temperature;
        }

        private void Update()
        {
            if (car != null && speedText != null)
                speedText.text = Mathf.RoundToInt(car.SpeedKmh) + " км/ч";

            if (drivetrain != null)
            {
                if (rpmText != null) rpmText.text = Mathf.RoundToInt(drivetrain.EngineRpm) + " об/мин";
                if (temperatureText != null) temperatureText.text = Mathf.RoundToInt(drivetrain.EngineTemperature) + " °C";
                if (gearText != null)
                {
                    int gear = drivetrain.CurrentGear;
                    gearText.text = gear < 0 ? "R" : gear == 0 ? "N" : gear.ToString();
                }
            }
        }
    }
}