using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Mechanics;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class WorkshopServicePanel : MonoBehaviour
    {
        private VehiclePartCondition[] parts;
        private WorkshopModeController workshop;
        private DrivetrainSimulator drivetrain;
        private GameObject window;
        private Text balanceText;
        private Text selectedText;
        private VehiclePartCondition selected;
        private int credits = 5000;
        private const string CreditsKey = "CMS3D_Credits";

        public void Configure(VehiclePartCondition[] vehicleParts, WorkshopModeController workshopController)
        {
            parts = vehicleParts;
            workshop = workshopController;
            credits = PlayerPrefs.GetInt(CreditsKey, 5000);
            Build();
            Refresh();
        }

        public void ConfigureDrivetrain(DrivetrainSimulator simulator) => drivetrain = simulator;

        public void OpenForPart(VehiclePartCondition part)
        {
            if (part != null) selected = part;
            Open();
            if (workshop != null && workshop.IsInWorkshop) Refresh();
        }

        public void Open()
        {
            if (window == null) Build();
            if (workshop == null || !workshop.IsInWorkshop)
            {
                selectedText.text = "Сначала переместите автомобиль в мастерскую.";
                window.SetActive(true);
                return;
            }
            window.SetActive(true);
            Refresh();
        }

        private void Build()
        {
            if (window != null) return;
            window = new GameObject("Workshop Service Menu", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(transform, false);
            RectTransform root = window.GetComponent<RectTransform>();
            root.anchorMin = new Vector2(0.5f, 0.5f);
            root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(900f, 850f);
            window.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.065f, 0.98f);

            balanceText = MakeText(window.transform, "Баланс", new Vector2(0.04f, 0.91f),
                new Vector2(0.96f, 0.99f), 30);
            selectedText = MakeText(window.transform, "Выберите деталь", new Vector2(0.04f, 0.12f),
                new Vector2(0.96f, 0.28f), 24);
            selectedText.alignment = TextAnchor.MiddleCenter;

            GameObject list = new GameObject("Parts List", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
            list.transform.SetParent(window.transform, false);
            RectTransform listRect = list.GetComponent<RectTransform>();
            listRect.anchorMin = new Vector2(0.06f, 0.32f);
            listRect.anchorMax = new Vector2(0.94f, 0.9f);
            listRect.offsetMin = Vector2.zero;
            listRect.offsetMax = Vector2.zero;
            list.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            list.GetComponent<Mask>().showMaskGraphic = false;

            GameObject content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(list.transform, false);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0f, Mathf.Max(520f, (parts == null ? 0 : parts.Length) * 38f));

            ScrollRect scroll = list.GetComponent<ScrollRect>();
            scroll.content = contentRect;
            scroll.viewport = listRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 38f;

            if (parts != null)
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    VehiclePartCondition part = parts[i];
                    if (part == null) continue;
                    int index = i;
                    Button button = MakeButton(content.transform, part.name, new Vector2(380f, -i * 38f),
                        new Vector2(760f, 35f), () => SelectPart(index));
                    button.gameObject.name = "Part " + i;
                    Text label = button.GetComponentInChildren<Text>();
                    label.alignment = TextAnchor.MiddleLeft;
                    label.text = part.name + " — " + part.Condition.ToString("0") + "% · " + part.QualityName + (part.IsInstalled ? "" : " [СНЯТА]");
                }
            }

            MakeButton(window.transform, "СНЯТЬ", new Vector2(-355f, -345f),
                new Vector2(150f, 65f), RemoveSelected);
            MakeButton(window.transform, "ПОЧИНИТЬ", new Vector2(-180f, -345f),
                new Vector2(160f, 65f), RepairSelected);
            MakeButton(window.transform, "УСТАНОВИТЬ", new Vector2(-5f, -345f),
                new Vector2(160f, 65f), ReplaceSelected);
            MakeButton(window.transform, "УЛУЧШИТЬ", new Vector2(170f, -345f),
                new Vector2(160f, 65f), UpgradeSelected);
            MakeButton(window.transform, "ЗАПРАВИТЬ", new Vector2(355f, -345f),
                new Vector2(150f, 65f), RefuelVehicle);
            MakeButton(window.transform, "ЗАКРЫТЬ", new Vector2(355f, 385f),
                new Vector2(150f, 55f), () => window.SetActive(false));
            window.SetActive(false);
        }

        private void SelectPart(int index)
        {
            if (parts == null || index < 0 || index >= parts.Length) return;
            selected = parts[index];
            Refresh();
        }

        private void RefuelVehicle()
        {
            if (!CanService() || drivetrain == null) return;
            float missing = drivetrain.FuelCapacity - drivetrain.FuelLiters;
            if (missing <= 0.05f) { selectedText.text = "Бак уже полный."; return; }
            int cost = Mathf.CeilToInt(missing * 2f);
            if (credits < cost) { selectedText.text = "Недостаточно средств. Нужно " + cost + " CR."; return; }
            credits -= cost;
            drivetrain.Refuel(missing);
            SaveCredits();
            Refresh();
        }

        private void RepairSelected()
        {
            if (!CanService() || selected == null) return;
            if (!selected.IsInstalled)
            {
                selectedText.text = "Компонент снят. Сначала установите его.";
                return;
            }
            int missing = Mathf.CeilToInt(100f - selected.Condition);
            int cost = Mathf.CeilToInt(missing * 3f);
            if (missing <= 0) { selectedText.text = "Деталь уже исправна."; return; }
            if (credits < cost) { selectedText.text = "Недостаточно средств. Нужно " + cost + " CR."; return; }
            credits -= cost;
            selected.Repair(100f);
            SaveCredits();
            Refresh();
        }

        private void ReplaceSelected()
        {
            if (!CanService() || selected == null) return;
            if (workshop == null || !workshop.IsLifted)
            {
                selectedText.text = "Для замены поднимите автомобиль на подъёмнике.";
                return;
            }
            int cost = 250 + Mathf.CeilToInt((100f - selected.Condition) * 8f);
            if (credits < cost) { selectedText.text = "Недостаточно средств. Нужно " + cost + " CR."; return; }
            credits -= cost;
            selected.Replace();
            SaveCredits();
            Refresh();
        }

        private void UpgradeSelected()
        {
            if (!CanService() || selected == null) return;
            if (workshop == null || !workshop.IsLifted)
            {
                selectedText.text = "Для установки улучшенного компонента поднимите автомобиль на подъёмнике.";
                return;
            }
            if (!selected.IsInstalled)
            {
                selectedText.text = "Сначала установите компонент.";
                return;
            }
            int nextQuality = selected.QualityLevel + 1;
            if (nextQuality > 2)
            {
                selectedText.text = "Установлен максимальный уровень качества: " + selected.QualityName + ".";
                return;
            }
            int cost = nextQuality == 1 ? 450 : 900;
            if (credits < cost)
            {
                selectedText.text = "Недостаточно средств. Нужно " + cost + " CR.";
                return;
            }
            credits -= cost;
            selected.SetQualityLevel(nextQuality);
            SaveCredits();
            Refresh();
            selectedText.text = selected.name + ": установлен компонент " + selected.QualityName +
                ". Эффективность узла повышена, ресурс зависит от выбранного типа.";
        }

        private void RemoveSelected()
        {
            if (!CanService() || selected == null) return;
            if (workshop == null || !workshop.IsLifted)
            {
                selectedText.text = "Для снятия детали поднимите автомобиль на подъёмнике.";
                return;
            }
            if (!selected.IsInstalled)
            {
                selectedText.text = "Этот компонент уже снят.";
                return;
            }
            selected.Remove();
            SaveCredits();
            Refresh();
            selectedText.text = selected.name + " снята. Установите исправную деталь, чтобы восстановить систему.";
        }

        private bool CanService()
        {
            if (workshop != null && workshop.IsInWorkshop) return true;
            if (selectedText != null) selectedText.text = "Обслуживание доступно только в мастерской.";
            return false;
        }

        public int Credits => credits;

        public bool TrySpendCredits(int amount)
        {
            if (amount < 0 || credits < amount) return false;
            credits -= amount;
            SaveCredits();
            Refresh();
            return true;
        }

        public void AddCredits(int amount)
        {
            if (amount <= 0) return;
            credits += amount;
            SaveCredits();
            Refresh();
        }

        private void SaveCredits()
        {
            PlayerPrefs.SetInt(CreditsKey, credits);
            PlayerPrefs.Save();
            if (parts != null)
                foreach (VehiclePartCondition part in parts)
                    if (part != null) part.SaveState();
        }

        private void Refresh()
        {
            if (balanceText != null) balanceText.text = "БАЛАНС: " + credits + " CR" +
                (drivetrain == null ? "" : " | ТОПЛИВО: " + drivetrain.FuelLiters.ToString("0.0") + " л");
            if (selectedText != null && selected != null)
                selectedText.text = selected.GetStatus() + "\nКачество: " + selected.QualityName +
                    "\nСостояние: " + selected.GetBehaviorAnalysis() + "\n" +
                    (selected.IsInstalled ? "Ремонт: " + Mathf.CeilToInt((100f - selected.Condition) * 3f) + " CR" : "Компонент снят — требуется установка") +
                    " | Установка/замена: " + (250 + Mathf.CeilToInt((100f - selected.Condition) * 8f)) + " CR";
            if (window != null && parts != null)
            {
                Transform list = window.transform.Find("Parts List");
                if (list != null)
                {
                    for (int i = 0; i < parts.Length; i++)
                    {
                        Transform item = list.Find("Content/Part " + i);
                        if (item != null && parts[i] != null)
                        {
                            Text label = item.GetComponentInChildren<Text>();
                            if (label != null) label.text = parts[i].name + " — " + parts[i].Condition.ToString("0") + "% · " + parts[i].QualityName + (parts[i].IsInstalled ? "" : " [СНЯТА]");
                        }
                    }
                }
            }
        }

        private Text MakeText(Transform parent, string value, Vector2 min, Vector2 max, int size)
        {
            GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size; text.color = Color.white;
            text.text = value; text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return text;
        }

        private Button MakeButton(Transform parent, string caption, Vector2 position, Vector2 size,
            UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = parent == window.transform ? new Vector2(0.5f, 0f) : new Vector2(0f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.1f, 0.28f, 0.2f, 0.96f);
            Button button = go.GetComponent<Button>();
            button.onClick.AddListener(action);
            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(go.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero; labelRect.offsetMax = Vector2.zero;
            Text label = labelObject.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 20; label.color = Color.white;
            label.text = caption; label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            return button;
        }
    }
}