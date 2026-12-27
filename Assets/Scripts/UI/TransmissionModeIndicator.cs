using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class TransmissionModeIndicator : MonoBehaviour
    {
        private DrivetrainSimulator drivetrain;
        private Text label;

        public void Configure(DrivetrainSimulator simulator, Text buttonLabel)
        {
            drivetrain = simulator;
            label = buttonLabel;
            Refresh();
        }

        private void Update() => Refresh();

        private void Refresh()
        {
            if (drivetrain == null || label == null) return;
            label.text = drivetrain.IsAutomatic ? "AUTO MODE" : "MANUAL MODE";
        }
    }
}