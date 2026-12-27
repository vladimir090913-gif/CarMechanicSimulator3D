using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class PartInspectionPanel : MonoBehaviour
    {
        private GameObject panel;
        private Text infoText;
        private VehiclePartCondition selectedPart;
        private WorkshopServicePanel servicePanel;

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
            infoText.text = part.GetStatus() + "\n" + part.GetTechnicalDescription() + "\n" +
                part.GetFailureSymptoms() + "\nНажми «В МАСТЕРСКУЮ», чтобы отремонтировать или заменить деталь за игровые кредиты.";
            panel.SetActive(true);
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
            panelRect.anchoredPosition = new Vector2(0f, 300f);
            panelRect.sizeDelta = new Vector2(650f, 190f);
            panel.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.07f, 0.94f);

            infoText = CreateText(panel.transform, "Part Info", new Vector2(0.04f, 0.38f),
                new Vector2(0.96f, 0.94f), 25);
            infoText.alignment = TextAnchor.MiddleCenter;
            infoText.fontSize = 19;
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