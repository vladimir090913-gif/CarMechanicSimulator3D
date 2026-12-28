using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Simulation;
using CarMechanicSimulator3D.Vehicle;

namespace CarMechanicSimulator3D.UI
{
    public class PartInspectionPanel : MonoBehaviour
    {
        private GameObject panel;
        private Text infoText;
        private VehiclePartCondition selectedPart;
        private WorkshopServicePanel servicePanel;
        private DrivetrainSimulator drivetrain;
        private CarController car;
        private float refreshTimer;

        public void ConfigureSimulation(DrivetrainSimulator simulator, CarController vehicle)
        {
            drivetrain = simulator;
            car = vehicle;
        }

        private void Update()
        {
            if (panel == null || !panel.activeSelf || selectedPart == null) return;
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer < 0.25f) return;
            refreshTimer = 0f;
            infoText.text = BuildInspectionText(selectedPart);
        }

        private void Awake()
        {
            Build();
        }

        public void ConfigureService(WorkshopServicePanel service) => servicePanel = service;

        public void Show(VehiclePartCondition part)
        {
            if (part == null) return;
            if (panel == null) Build();
            selectedPart = part;
            infoText.text = BuildInspectionText(part);
            panel.SetActive(true);
        }

        private string BuildInspectionText(VehiclePartCondition part)
        {
            string report = part.GetStatus() + "\n" + part.GetTechnicalDescription() + "\n" +
                part.GetFailureSymptoms() + "\n" + part.GetBehaviorAnalysis();
            if (drivetrain != null)
                report += "\n\nТЕКУЩАЯ СИМУЛЯЦИЯ: " +
                    (car == null ? "" : "скорость " + car.SpeedKmh.ToString("0") + " км/ч | ") +
                    "двигатель " + (drivetrain.EngineRunning ? "включён" : "выключен") +
                    " | " + drivetrain.EngineRpm.ToString("0") + " об/мин | " +
                    drivetrain.EngineTemperature.ToString("0") + " °C (" + drivetrain.EngineTemperatureStatus + ") | ресурс мотора " +
                    (100f - drivetrain.EngineWear).ToString("0") + "% | передача " +
                    drivetrain.GearLabel + " | топливо " + drivetrain.FuelLiters.ToString("0.0") + " л";
            return report;
        }

        public void Hide()
        {
            if (panel != null) panel.SetActive(false);
            selectedPart = null;
        }

        private void Build()
        {
            if (panel != null) return;
            panel = new GameObject("Part Inspection", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0f);
            panelRect.anchorMax = new Vector2(0.5f, 0f);
            panelRect.pivot = new Vector2(0.5f, 0f);
            panelRect.anchoredPosition = new Vector2(0f, 255f);
            panelRect.sizeDelta = new Vector2(820f, 350f);
            panel.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.07f, 0.94f);

            infoText = CreateText(panel.transform, "Part Info", new Vector2(0.04f, 0.36f),
                new Vector2(0.96f, 0.96f), 25);
            infoText.alignment = TextAnchor.MiddleCenter;
            infoText.fontSize = 17;
            infoText.horizontalOverflow = HorizontalWrapMode.Wrap;
            infoText.verticalOverflow = VerticalWrapMode.Overflow;
            CreateButton(panel.transform, "В МАСТЕРСКУЮ", new Vector2(-145f, 42f), OpenServiceForSelected);
            CreateButton(panel.transform, "ЗАКРЫТЬ", new Vector2(145f, 42f), Hide);
            panel.SetActive(false);
        }

        private void OpenServiceForSelected()
        {
            if (selectedPart == null || servicePanel == null) return;
            VehiclePartCondition part = selectedPart;
            Hide();
            servicePanel.OpenForPart(part);
        }

        private Text CreateText(Transform parent, string name, Vector2 min, Vector2 max, int fontSize)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = Color.white;
            text.text = "Деталь";
            text.raycastTarget = false;
            return text;
        }

        private void CreateButton(Transform parent, string caption, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(240f, 65f);
            buttonObject.GetComponent<Image>().color = new Color(0.1f, 0.32f, 0.2f, 1f);
            buttonObject.GetComponent<Button>().onClick.AddListener(action);
            Text label = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, 23);
            label.text = caption;
            label.alignment = TextAnchor.MiddleCenter;
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }
    }
}