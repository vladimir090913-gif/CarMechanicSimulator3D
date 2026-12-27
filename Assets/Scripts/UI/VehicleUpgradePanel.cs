using UnityEngine;
using UnityEngine.UI;
using CarMechanicSimulator3D.Mechanics;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.UI
{
    public class VehicleUpgradePanel : MonoBehaviour
    {
        private DrivetrainSimulator drivetrain;
        private WorkshopModeController workshop;
        private WorkshopServicePanel service;
        private GameObject window;
        private Text status;

        public void Configure(DrivetrainSimulator simulator, WorkshopModeController workshopController,
            WorkshopServicePanel servicePanel)
        {
            drivetrain = simulator;
            workshop = workshopController;
            service = servicePanel;
            Build();
            Refresh();
        }

        public void Open()
        {
            if (window == null) Build();
            window.SetActive(true);
            Refresh();
            if (workshop == null || !workshop.IsInWorkshop)
                status.text = "ТЮНИНГ ДОСТУПЕН ТОЛЬКО В МАСТЕРСКОЙ. Переместите автомобиль в сервисную зону.";
        }

        private void Build()
        {
            if (window != null) return;
            window = new GameObject("Engine and Gearbox Upgrades", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(transform, false);
            RectTransform root = window.GetComponent<RectTransform>();
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(850f, 690f);
            window.GetComponent<Image>().color = new Color(0.025f, 0.045f, 0.065f, 0.98f);

            Text title = MakeText(window.transform, "ТЮНИНГ ДВИГАТЕЛЯ И КПП",
                new Vector2(0.04f, 0.88f), new Vector2(0.96f, 0.98f), 30);
            status = MakeText(window.transform, "Выберите конфигурацию.",
                new Vector2(0.05f, 0.69f), new Vector2(0.95f, 0.86f), 22);

            MakeText(window.transform, "ДВИГАТЕЛЬ", new Vector2(0.05f, 0.58f),
                new Vector2(0.95f, 0.68f), 24);
            MakeButton(window.transform, "STANDARD · 0 CR", new Vector2(-190f, 150f),
                () => BuyEngine(0));
            MakeButton(window.transform, "SPORT · 1200 CR", new Vector2(190f, 150f),
                () => BuyEngine(1));
            MakeButton(window.transform, "ECONOMY · 850 CR", new Vector2(0f, 75f),
                () => BuyEngine(2));

            MakeText(window.transform, "КОРОБКА ПЕРЕДАЧ", new Vector2(0.05f, 0.32f),
                new Vector2(0.95f, 0.43f), 24);
            MakeButton(window.transform, "STREET · 0 CR", new Vector2(-190f, -105f),
                () => BuyGearbox(0));
            MakeButton(window.transform, "SPORT · 950 CR", new Vector2(190f, -105f),
                () => BuyGearbox(1));
            MakeButton(window.transform, "SHORT RATIO · 700 CR", new Vector2(0f, -180f),
                () => BuyGearbox(2));
            MakeButton(window.transform, "CLOSE", new Vector2(0f, -275f),
                () => window.SetActive(false));

            window.SetActive(false);
        }

        private void BuyEngine(int preset)
        {
            if (!CanTune()) return;
            int cost = preset == 1 ? 1200 : preset == 2 ? 850 : 0;
            if (drivetrain.EnginePresetName == (preset == 1 ? "SPORT" : preset == 2 ? "ECONOMY" : "STANDARD"))
            {
                status.text = "Этот двигатель уже установлен.";
                return;
            }
            if (service == null || !service.TrySpendCredits(cost))
            {
                status.text = "Недостаточно кредитов. Нужно " + cost + " CR.";
                return;
            }
            drivetrain.SetEnginePreset(preset);
            Refresh();
            status.text = "Установлен двигатель " + drivetrain.EnginePresetName +
                ". Мощность и расход топлива изменены.";
        }

        private void BuyGearbox(int preset)
        {
            if (!CanTune()) return;
            int cost = preset == 1 ? 950 : preset == 2 ? 700 : 0;
            string name = preset == 1 ? "SPORT" : preset == 2 ? "SHORT RATIO" : "STREET";
            if (drivetrain.GearboxPresetName == name)
            {
                status.text = "Эта коробка передач уже установлена.";
                return;
            }
            if (service == null || !service.TrySpendCredits(cost))
            {
                status.text = "Недостаточно кредитов. Нужно " + cost + " CR.";
                return;
            }
            drivetrain.SetGearboxPreset(preset);
            Refresh();
            status.text = "Установлена КПП " + drivetrain.GearboxPresetName +
                ". Передаточные числа и главная пара изменены.";
        }

        private bool CanTune()
        {
            if (drivetrain == null || service == null) return false;
            if (workshop != null && workshop.IsInWorkshop) return true;
            status.text = "Сначала переведите автомобиль в мастерскую.";
            return false;
        }

        private void Refresh()
        {
            if (status == null || drivetrain == null) return;
            status.text = "Установлено: " + drivetrain.EnginePresetName + " / " +
                drivetrain.GearboxPresetName + "\nБаланс: " + (service == null ? 0 : service.Credits) + " CR";
        }

        private Text MakeText(Transform parent, string value, Vector2 min, Vector2 max, int size)
        {
            GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size;
            text.color = Color.white;
            text.text = value;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return text;
        }

        private void MakeButton(Transform parent, string caption, Vector2 position,
            UnityEngine.Events.UnityAction action)
        {
            GameObject go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(300f, 62f);
            go.GetComponent<Image>().color = new Color(0.1f, 0.32f, 0.2f, 0.98f);
            go.GetComponent<Button>().onClick.AddListener(action);

            Text label = MakeText(go.transform, caption, Vector2.zero, Vector2.one, 20);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }
    }
}