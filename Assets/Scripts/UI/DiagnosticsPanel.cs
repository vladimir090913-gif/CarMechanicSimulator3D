using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Simulation;
using CarMechanicSimulator3D.Diagnostics;

namespace CarMechanicSimulator3D.UI
{
    public class DiagnosticsPanel : MonoBehaviour
    {
        private TechnicalDiagnostics diagnostics;
        private VehicleWearManager wearManager;
        private GameObject panelObject;
        private Text reportText;

        public void Configure(TechnicalDiagnostics reportSource, VehicleWearManager repairSource)
        {
            diagnostics = reportSource;
            wearManager = repairSource;
            BuildPanel();
        }

        public void ShowReport()
        {
            if (panelObject == null) BuildPanel();
            reportText.text = diagnostics != null
                ? diagnostics.CreateReport()
                : "Диагностика пока недоступна.";
            panelObject.SetActive(true);
        }

        private void BuildPanel()
        {
            if (panelObject != null) return;

            panelObject = new GameObject("Diagnostics Window", typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(transform, false);
            RectTransform rect = panelObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(760f, 650f);
            panelObject.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.08f, 0.97f);

            reportText = CreateText(panelObject.transform, "Report",
                new Vector2(0.05f, 0.2f), new Vector2(0.95f, 0.92f), 25);
            reportText.alignment = TextAnchor.UpperLeft;
            reportText.horizontalOverflow = HorizontalWrapMode.Wrap;
            reportText.verticalOverflow = VerticalWrapMode.Overflow;

            CreateButton(panelObject.transform, "REPAIR ALL", new Vector2(-150f, -260f), () =>
            {
                if (wearManager != null) wearManager.RepairAll();
                ShowReport();
            });
            CreateButton(panelObject.transform, "CLOSE", new Vector2(150f, -260f),
                () => panelObject.SetActive(false));

            panelObject.SetActive(false);
        }

        private Text CreateText(Transform parent, string objectName, Vector2 min, Vector2 max, int size)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.text = "Диагностика автомобиля";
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
            rect.sizeDelta = new Vector2(240f, 76f);
            buttonObject.GetComponent<Image>().color = new Color(0.12f, 0.32f, 0.22f, 1f);
            buttonObject.GetComponent<Button>().onClick.AddListener(action);

            Text label = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, 24);
            label.text = caption;
            label.alignment = TextAnchor.MiddleCenter;
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }
    }
}