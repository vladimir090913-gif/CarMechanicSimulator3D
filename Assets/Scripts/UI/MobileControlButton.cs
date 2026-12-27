using UnityEngine;
using UnityEngine.EventSystems;
using CarMechanicSimulator3D.Vehicle;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class MobileControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum ControlAction
        {
            Throttle, Brake, SteerLeft, SteerRight, Handbrake, Clutch, ShiftUp, ShiftDown
        }

        [SerializeField] private ControlAction action;
        [SerializeField] private CarController car;
        [SerializeField] private DrivetrainSimulator drivetrain;

        private bool held;

        public void Configure(ControlAction newAction, CarController carController, DrivetrainSimulator simulator)
        {
            action = newAction;
            car = carController;
            drivetrain = simulator;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            held = true;
            Apply();
            if (action == ControlAction.ShiftUp && drivetrain != null) drivetrain.ShiftUp();
            if (action == ControlAction.ShiftDown && drivetrain != null) drivetrain.ShiftDown();
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void Update()
        {
            if (held) Apply();
        }

        private void Apply()
        {
            if (car == null) return;
            switch (action)
            {
                case ControlAction.Throttle: car.SetThrottle(1f); break;
                case ControlAction.Brake: car.SetBrake(1f); break;
                case ControlAction.SteerLeft: car.SetSteering(-1f); break;
                case ControlAction.SteerRight: car.SetSteering(1f); break;
                case ControlAction.Handbrake: car.SetHandbrake(true); break;
                case ControlAction.Clutch: if (drivetrain != null) drivetrain.SetClutch(1f); break;
            }
        }

        private void Release()
        {
            if (!held) return;
            held = false;
            if (car == null) return;

            switch (action)
            {
                case ControlAction.Throttle: car.SetThrottle(0f); break;
                case ControlAction.Brake: car.SetBrake(0f); break;
                case ControlAction.SteerLeft:
                case ControlAction.SteerRight: car.SetSteering(0f); break;
                case ControlAction.Handbrake: car.SetHandbrake(false); break;
                case ControlAction.Clutch: if (drivetrain != null) drivetrain.SetClutch(0f); break;
            }
        }

        private void OnDisable() => Release();
    }
}