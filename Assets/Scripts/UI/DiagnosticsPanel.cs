using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Diagnostics;

namespace CarMechanicSimulator3D.UI
{
    public class DiagnosticsPanel : MonoBehaviour
    {
        private TechnicalDiagnostics diagnostics;
        private WorkshopServicePanel servicePanel;
        private GameObject panelObject;
        private Text reportText;
        private RectTransform reportContent;
        private RectTransform reportViewport;
        private ScrollRect reportScroll;

        public void Configure(TechnicalDiagnostics reportSource, WorkshopServicePanel workshopService)
        {
            diagnostics = reportSource;
            servicePanel = workshopService;
            BuildPanel();
        }

        public void ShowReport()
        {
            if (panelObject == null) BuildPanel();
            reportText.text = diagnostics != null
                ? diagnostics.CreateReport()
                : "Диагностика пока недоступна.";
            panelObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            float preferredHeight = reportText.preferredHeight + 24f;
            reportText.rectTransform.sizeDelta = new Vector2(0f, preferredHeight);
            reportContent.sizeDelta = new Vector2(0f, Mathf.Max(reportViewport.rect.height, preferredHeight));
            reportScroll.verticalNormalizedPosition = 1f;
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

            GameObject viewportObject = new GameObject("Report Viewport",
                typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
            viewportObject.transform.SetParent(panelObject.transform, false);
            reportViewport = viewportObject.GetComponent<RectTransform>();
            reportViewport.anchorMin = new Vector2(0.05f, 0.2f);
            reportViewport.anchorMax = new Vector2(0.95f, 0.92f);
            reportViewport.offsetMin = Vector2.zero;
            reportViewport.offsetMax = Vector2.zero;
            viewportObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            viewportObject.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentObject = new GameObject("Report Content", typeof(RectTransform));
            contentObject.transform.SetParent(viewportObject.transform, false);
            reportContent = contentObject.GetComponent<RectTransform>();
            reportContent.anchorMin = new Vector2(0f, 1f);
            reportContent.anchorMax = new Vector2(1f, 1f);
            reportContent.pivot = new Vector2(0.5f, 1f);
            reportContent.sizeDelta = new Vector2(0f, 600f);

            reportText = CreateText(contentObject.transform, "Report",
                new Vector2(0.02f, 0f), new Vector2(0.98f, 1f), 19);
            reportText.alignment = TextAnchor.UpperLeft;
            reportText.horizontalOverflow = HorizontalWrapMode.Wrap;
            reportText.verticalOverflow = VerticalWrapMode.Overflow;
            reportText.rectTransform.anchorMin = new Vector2(0.02f, 1f);
            reportText.rectTransform.anchorMax = new Vector2(0.98f, 1f);
            reportText.rectTransform.pivot = new Vector2(0.5f, 1f);
            reportText.rectTransform.anchoredPosition = Vector2.zero;
            reportText.rectTransform.sizeDelta = new Vector2(0f, 600f);

            reportScroll = viewportObject.GetComponent<ScrollRect>();
            reportScroll.content = reportContent;
            reportScroll.viewport = reportViewport;
            reportScroll.horizontal = false;
            reportScroll.vertical = true;
            reportScroll.movementType = ScrollRect.MovementType.Clamped;
            reportScroll.scrollSensitivity = 35f;

            CreateButton(panelObject.transform, "OPEN WORKSHOP", new Vector2(-150f, -260f), () =>
            {
                panelObject.SetActive(false);
                if (servicePanel != null) servicePanel.Open();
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