using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class EngineStatusIndicator : MonoBehaviour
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
            label.text = drivetrain.EngineRunning ? "ENGINE: ON" : "ENGINE: OFF";
            label.color = drivetrain.EngineRunning ? new Color(0.55f, 1f, 0.62f) : new Color(1f, 0.55f, 0.45f);
        }
    }
}