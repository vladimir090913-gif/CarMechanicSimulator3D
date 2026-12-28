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
        [SerializeField] private Text fuelText;

        public void Configure(CarController vehicle, DrivetrainSimulator simulator, Text speed, Text rpm, Text gear, Text temperature, Text fuel)
        {
            car = vehicle;
            drivetrain = simulator;
            speedText = speed;
            rpmText = rpm;
            gearText = gear;
            temperatureText = temperature;
            fuelText = fuel;
        }

        private void Update()
        {
            if (car != null && speedText != null)
                speedText.text = Mathf.RoundToInt(car.SpeedKmh) + " км/ч";

            if (drivetrain != null)
            {
                if (rpmText != null) rpmText.text = Mathf.RoundToInt(drivetrain.EngineRpm) + " об/мин";
                if (fuelText != null)
                {
                    fuelText.text = "ТОПЛИВО " + drivetrain.FuelLiters.ToString("0.0") + " л";
                    fuelText.color = drivetrain.FuelPercent <= 10f ? Color.red : drivetrain.FuelPercent <= 25f ? new Color(1f, 0.65f, 0.1f) : Color.white;
                }
                if (temperatureText != null)
                {
                    temperatureText.text = Mathf.RoundToInt(drivetrain.EngineTemperature) + " °C";
                    if (car != null && car.MaximumBrakeFadePercent >= 15f)
                        temperatureText.text += " | ТОРМОЗА " + (100f - car.MaximumBrakeFadePercent).ToString("0") + "%";
                    temperatureText.color = drivetrain.EngineTemperature >= 110f ||
                        (car != null && car.MaximumBrakeFadePercent >= 45f) ? Color.red :
                        drivetrain.EngineTemperature >= 100f ||
                        (car != null && car.MaximumBrakeFadePercent >= 15f) ? new Color(1f, 0.65f, 0.1f) : Color.white;
                }
                if (gearText != null)
                    gearText.text = drivetrain.GearLabel;
            }
        }
    }
}