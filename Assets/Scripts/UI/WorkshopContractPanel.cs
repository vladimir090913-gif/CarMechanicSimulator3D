using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Mechanics;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class WorkshopContractPanel : MonoBehaviour
    {
        private VehiclePartCondition[] parts;
        private WorkshopModeController workshop;
        private WorkshopServicePanel service;
        private GameObject window;
        private Text details;
        private Button acceptButton;
        private Button claimButton;
        private VehiclePartCondition activePart;
        private int reward;
        private bool active;
        private float refreshTimer;

        private const string ActiveKey = "CMS3D_ContractActive";
        private const string PartKey = "CMS3D_ContractPart";
        private const string RewardKey = "CMS3D_ContractReward";

        public void Configure(VehiclePartCondition[] vehicleParts, WorkshopModeController workshopController,
            WorkshopServicePanel servicePanel)
        {
            parts = vehicleParts;
            workshop = workshopController;
            service = servicePanel;
            RestoreContract();
            Build();
            Refresh();
        }

        public void Open()
        {
            if (window == null) Build();
            window.SetActive(true);
            Refresh();
        }

        private void Update()
        {
            if (window == null || !window.activeSelf) return;
            refreshTimer += Time.unscaledDeltaTime;
            if (refreshTimer >= 0.35f)
            {
                refreshTimer = 0f;
                Refresh();
            }
        }

        private void RestoreContract()
        {
            active = PlayerPrefs.GetInt(ActiveKey, 0) == 1;
            reward = PlayerPrefs.GetInt(RewardKey, 0);
            string partName = PlayerPrefs.GetString(PartKey, string.Empty);
            if (!string.IsNullOrEmpty(partName) && parts != null)
            {
                foreach (VehiclePartCondition part in parts)
                    if (part != null && part.name == partName) { activePart = part; break; }
            }
            if (activePart == null) active = false;
            if (!active) ClearSavedContract();
        }

        private void Build()
        {
            if (window != null) return;
            window = new GameObject("Workshop Contracts", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(transform, false);
            RectTransform root = window.GetComponent<RectTransform>();
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(760f, 470f);
            window.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.065f, 0.98f);

            Text title = MakeText(window.transform, "ЗАКАЗЫ МАСТЕРСКОЙ",
                new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.96f), 30);
            details = MakeText(window.transform, "Нет активного заказа.",
                new Vector2(0.08f, 0.34f), new Vector2(0.92f, 0.76f), 25);
            details.alignment = TextAnchor.MiddleCenter;
            acceptButton = MakeButton("ВЗЯТЬ ЗАКАЗ", new Vector2(-175f, -155f), AcceptContract);
            claimButton = MakeButton("СДАТЬ ЗАКАЗ", new Vector2(175f, -155f), ClaimContract);
            MakeButton("ЗАКРЫТЬ", new Vector2(0f, -205f), () => window.SetActive(false));
            window.SetActive(false);
        }

        private void AcceptContract()
        {
            if (active) return;
            if (workshop == null || !workshop.IsInWorkshop)
            {
                details.text = "Сначала переведите автомобиль в режим мастерской.";
                return;
            }
            if (parts == null || parts.Length == 0) return;

            activePart = null;
            float lowest = 101f;
            foreach (VehiclePartCondition part in parts)
            {
                if (part != null && part.Condition < lowest)
                {
                    lowest = part.Condition;
                    activePart = part;
                }
            }
            if (activePart == null) return;
            if (lowest >= 95f)
            {
                activePart = null;
                details.text = "Все детали в хорошем состоянии. Сначала поездите и получите износ, затем возвращайтесь за заказом.";
                return;
            }

            reward = 350 + Mathf.RoundToInt((100f - activePart.Condition) * 12f);
            active = true;
            PlayerPrefs.SetInt(ActiveKey, 1);
            PlayerPrefs.SetString(PartKey, activePart.name);
            PlayerPrefs.SetInt(RewardKey, reward);
            PlayerPrefs.Save();
            Refresh();
        }

        private void ClaimContract()
        {
            if (!active || activePart == null) return;
            if (workshop == null || !workshop.IsInWorkshop)
            {
                details.text = "Заказ можно сдать только в мастерской.";
                return;
            }
            if (!activePart.IsInstalled || activePart.Condition < 95f)
            {
                details.text = !activePart.IsInstalled
                    ? "Компонент ещё не установлен. Установите его и восстановите состояние минимум до 95%."
                    : "Деталь ещё не готова. Нужно минимум 95% состояния. Сейчас: " +
                        activePart.Condition.ToString("0") + "%.";
                return;
            }
            if (service != null) service.AddCredits(reward);
            active = false;
            activePart = null;
            reward = 0;
            ClearSavedContract();
            Refresh();
        }

        private void ClearSavedContract()
        {
            PlayerPrefs.SetInt(ActiveKey, 0);
            PlayerPrefs.DeleteKey(PartKey);
            PlayerPrefs.DeleteKey(RewardKey);
            PlayerPrefs.Save();
        }

        private void Refresh()
        {
            if (details == null) return;
            if (!active || activePart == null)
            {
                details.text = "Новый заказ: возьмите автомобиль в мастерскую и нажмите «ВЗЯТЬ ЗАКАЗ».\n" +
                    "Нужно восстановить самую изношенную деталь до 95%. За работу начисляются кредиты.";
                acceptButton.interactable = true;
                claimButton.interactable = false;
                return;
            }

            details.text = "ЗАКАЗ В РАБОТЕ\n\nДеталь: " + activePart.name +
                "\nУстановлена: " + (activePart.IsInstalled ? "да" : "нет") +
                "\nТекущее состояние: " + activePart.Condition.ToString("0") + "%" +
                "\nТребуется: 95%\n\nНаграда: " + reward + " CR";
            acceptButton.interactable = false;
            claimButton.interactable = activePart.IsInstalled && activePart.Condition >= 95f;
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

        private Button MakeButton(string caption, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(window.transform, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(260f, 62f);
            go.GetComponent<Image>().color = new Color(0.1f, 0.32f, 0.2f, 0.98f);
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