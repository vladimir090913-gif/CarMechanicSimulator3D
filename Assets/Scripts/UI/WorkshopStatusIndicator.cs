using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Mechanics;

namespace CarMechanicSimulator3D.UI
{
    public class WorkshopStatusIndicator : MonoBehaviour
    {
        private WorkshopModeController workshop;
        private Text label;

        public void Configure(WorkshopModeController controller, Text target)
        {
            workshop = controller;
            label = target;
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (workshop == null || label == null) return;
            string state = workshop.IsInWorkshop
                ? (workshop.IsLifted ? "МАСТЕРСКАЯ · ПОДЪЁМНИК ВКЛЮЧЁН" : "МАСТЕРСКАЯ · АВТОМОБИЛЬ НА ЗЕМЛЕ")
                : "ТЕСТОВАЯ ПЛОЩАДКА";
            label.text = string.IsNullOrEmpty(workshop.LastActionMessage)
                ? state : state + "\n" + workshop.LastActionMessage;
        }
    }
}