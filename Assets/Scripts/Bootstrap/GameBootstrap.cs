using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using CarMechanicSimulator3D.Mechanics;
using CarMechanicSimulator3D.Vehicle;
using CarMechanicSimulator3D.Simulation;
using CarMechanicSimulator3D.UI;

namespace CarMechanicSimulator3D.Bootstrap
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private bool createDemoEnvironment = true;

        private void Start()
        {
            if (!buildOnStart) return;
            BuildDemo();
        }

        [ContextMenu("Build Demo Scene")]
        public void BuildDemo()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Time.fixedDeltaTime = 0.02f;
            if (createDemoEnvironment) CreateEnvironment();
            GameObject car = CreateCar();
            Camera gameCamera = CreateCamera(car.transform);
            CreateInterface(car, gameCamera);
        }

        private void CreateEnvironment()
        {
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Demo Test Track";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.19f, 0.21f, 0.23f));

            GameObject lightObject = new GameObject("Sun");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.8f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject workshopFloor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            workshopFloor.name = "Workshop Service Bay";
            workshopFloor.transform.position = new Vector3(25f, -0.12f, 0f);
            workshopFloor.transform.localScale = new Vector3(15f, 0.24f, 14f);
            workshopFloor.GetComponent<Renderer>().material = MakeMaterial(new Color(0.28f, 0.3f, 0.32f));

            CreateWorldBox("Workshop Back Wall", new Vector3(25f, 2.45f, 7.1f),
                new Vector3(15f, 4.9f, 0.3f), new Color(0.16f, 0.18f, 0.2f));
            CreateWorldBox("Workshop Side Wall", new Vector3(32.35f, 2.45f, 0f),
                new Vector3(0.3f, 4.9f, 14f), new Color(0.19f, 0.21f, 0.23f));
            CreateWorldBox("Tool Cabinet", new Vector3(20.1f, 0.9f, 6.35f),
                new Vector3(2.4f, 1.8f, 0.75f), new Color(0.08f, 0.12f, 0.16f));
            CreateWorldBox("Workbench Top", new Vector3(28.3f, 1.05f, 6.2f),
                new Vector3(3.2f, 0.16f, 0.9f), new Color(0.38f, 0.25f, 0.13f));
            CreateWorldBox("Workbench Legs", new Vector3(28.3f, 0.52f, 6.2f),
                new Vector3(2.9f, 1.05f, 0.12f), new Color(0.12f, 0.14f, 0.16f));
            CreateWorldBox("Workshop Safety Line Left", new Vector3(18.1f, 0.015f, 0f),
                new Vector3(0.12f, 0.025f, 12.5f), new Color(0.95f, 0.72f, 0.08f));
            CreateWorldBox("Workshop Safety Line Right", new Vector3(31.9f, 0.015f, 0f),
                new Vector3(0.12f, 0.025f, 12.5f), new Color(0.95f, 0.72f, 0.08f));

            for (int lamp = 0; lamp < 3; lamp++)
            {
                GameObject lampObject = new GameObject("Workshop Ceiling Light " + (lamp + 1));
                lampObject.transform.position = new Vector3(20.5f + lamp * 4.5f, 4.1f, 0f);
                Light point = lampObject.AddComponent<Light>();
                point.type = LightType.Point;
                point.range = 9f;
                point.intensity = 1.1f;
                point.color = new Color(0.82f, 0.9f, 1f);
                CreateWorldBox("Workshop Lamp Housing " + (lamp + 1),
                    lampObject.transform.position + Vector3.down * 0.18f,
                    new Vector3(1.2f, 0.12f, 0.45f), new Color(0.78f, 0.82f, 0.86f));
            }

            for (int dash = -5; dash <= 5; dash++)
                CreateWorldBox("Track Center Marking " + dash, new Vector3(0f, 0.012f, dash * 9f),
                    new Vector3(0.16f, 0.025f, 4f), new Color(0.86f, 0.87f, 0.82f));

            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    post.name = "Hydraulic Lift Post";
                    post.transform.position = new Vector3(23.4f + x * 3.2f, 1.55f, -2.1f + z * 4.2f);
                    post.transform.localScale = new Vector3(0.22f, 3.1f, 0.22f);
                    post.GetComponent<Renderer>().material = MakeMaterial(new Color(0.85f, 0.18f, 0.08f));
                }
            }

            GameObject[] markers = new GameObject[4];
            Vector3[] positions = {
                new Vector3(-8f, 0.1f, 12f), new Vector3(8f, 0.1f, 12f),
                new Vector3(-8f, 0.1f, 32f), new Vector3(8f, 0.1f, 32f)
            };
            for (int i = 0; i < markers.Length; i++)
            {
                markers[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
                markers[i].name = "Track Barrier " + (i + 1);
                markers[i].transform.position = positions[i];
                markers[i].transform.localScale = new Vector3(0.35f, 0.5f, 18f);
                markers[i].GetComponent<Renderer>().material = MakeMaterial(new Color(0.85f, 0.35f, 0.08f));
            }
        }

        private GameObject CreateWorldBox(string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().material = MakeMaterial(color);
            return box;
        }

        private GameObject CreateCar()
        {
            GameObject root = new GameObject("Player Car");
            root.transform.position = new Vector3(0f, 0.65f, 0f);
            Rigidbody body = root.AddComponent<Rigidbody>();
            body.mass = 1250f;
            body.drag = 0.025f;
            body.angularDrag = 0.6f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.centerOfMass = new Vector3(0f, -0.35f, 0f);
            List<Renderer> bodyRenderers = new List<Renderer>();

            bodyRenderers.Add(CreateBodyPart(root.transform, "Lower Body", new Vector3(0f, 0.15f, 0f),
                new Vector3(1.8f, 0.5f, 3.8f), new Color(0.08f, 0.32f, 0.78f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Cabin", new Vector3(0f, 0.62f, -0.25f),
                new Vector3(1.48f, 0.72f, 1.85f), new Color(0.12f, 0.38f, 0.82f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Front Bumper", new Vector3(0f, -0.02f, 1.95f),
                new Vector3(1.82f, 0.22f, 0.18f), new Color(0.12f, 0.12f, 0.14f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Rear Bumper", new Vector3(0f, -0.02f, -1.95f),
                new Vector3(1.82f, 0.22f, 0.18f), new Color(0.12f, 0.12f, 0.14f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Hood", new Vector3(0f, 0.48f, 1.05f),
                new Vector3(1.55f, 0.12f, 1.05f), new Color(0.07f, 0.29f, 0.72f)).GetComponent<Renderer>());

            bodyRenderers.Add(CreateBodyPart(root.transform, "Front Windshield", new Vector3(0f, 0.9f, 0.68f),
                new Vector3(1.32f, 0.38f, 0.045f), new Color(0.08f, 0.15f, 0.19f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Rear Window", new Vector3(0f, 0.9f, -1.18f),
                new Vector3(1.28f, 0.36f, 0.045f), new Color(0.08f, 0.15f, 0.19f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Side Window", new Vector3(-0.75f, 0.82f, -0.25f),
                new Vector3(0.045f, 0.4f, 1.15f), new Color(0.08f, 0.15f, 0.19f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Side Window", new Vector3(0.75f, 0.82f, -0.25f),
                new Vector3(0.045f, 0.4f, 1.15f), new Color(0.08f, 0.15f, 0.19f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Headlight", new Vector3(-0.58f, 0.18f, 2.045f),
                new Vector3(0.38f, 0.16f, 0.055f), new Color(0.9f, 0.88f, 0.68f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Headlight", new Vector3(0.58f, 0.18f, 2.045f),
                new Vector3(0.38f, 0.16f, 0.055f), new Color(0.9f, 0.88f, 0.68f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Tail Light", new Vector3(-0.58f, 0.18f, -2.045f),
                new Vector3(0.34f, 0.16f, 0.055f), new Color(0.72f, 0.06f, 0.04f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Tail Light", new Vector3(0.58f, 0.18f, -2.045f),
                new Vector3(0.34f, 0.16f, 0.055f), new Color(0.72f, 0.06f, 0.04f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Front Grille", new Vector3(0f, 0.02f, 2.05f),
                new Vector3(0.7f, 0.14f, 0.045f), new Color(0.035f, 0.04f, 0.045f)).GetComponent<Renderer>());

            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Mirror", new Vector3(-0.88f, 0.68f, 0.55f),
                new Vector3(0.22f, 0.14f, 0.3f), new Color(0.06f, 0.07f, 0.08f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Mirror", new Vector3(0.88f, 0.68f, 0.55f),
                new Vector3(0.22f, 0.14f, 0.3f), new Color(0.06f, 0.07f, 0.08f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Door Handle", new Vector3(-0.91f, 0.28f, -0.35f),
                new Vector3(0.035f, 0.055f, 0.22f), new Color(0.68f, 0.7f, 0.72f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Door Handle", new Vector3(0.91f, 0.28f, -0.35f),
                new Vector3(0.035f, 0.055f, 0.22f), new Color(0.68f, 0.7f, 0.72f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Left Side Skirt", new Vector3(-0.88f, -0.08f, -0.05f),
                new Vector3(0.12f, 0.16f, 2.45f), new Color(0.045f, 0.05f, 0.06f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Right Side Skirt", new Vector3(0.88f, -0.08f, -0.05f),
                new Vector3(0.12f, 0.16f, 2.45f), new Color(0.045f, 0.05f, 0.06f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Hood Vent Left", new Vector3(-0.38f, 0.55f, 1.12f),
                new Vector3(0.12f, 0.035f, 0.48f), new Color(0.025f, 0.03f, 0.035f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Hood Vent Right", new Vector3(0.38f, 0.55f, 1.12f),
                new Vector3(0.12f, 0.035f, 0.48f), new Color(0.025f, 0.03f, 0.035f)).GetComponent<Renderer>());
            bodyRenderers.Add(CreateBodyPart(root.transform, "Rear Spoiler", new Vector3(0f, 0.83f, -1.92f),
                new Vector3(1.45f, 0.08f, 0.28f), new Color(0.045f, 0.05f, 0.06f)).GetComponent<Renderer>());

            WheelCollider fl = CreateWheel(root.transform, "Front Left Wheel", -0.94f, 1.25f);
            WheelCollider fr = CreateWheel(root.transform, "Front Right Wheel", 0.94f, 1.25f);
            WheelCollider rl = CreateWheel(root.transform, "Rear Left Wheel", -0.94f, -1.25f);
            WheelCollider rr = CreateWheel(root.transform, "Rear Right Wheel", 0.94f, -1.25f);

            bodyRenderers.AddRange(fl.GetComponentsInChildren<Renderer>());
            bodyRenderers.AddRange(fr.GetComponentsInChildren<Renderer>());
            bodyRenderers.AddRange(rl.GetComponentsInChildren<Renderer>());
            bodyRenderers.AddRange(rr.GetComponentsInChildren<Renderer>());

            CarController controller = root.AddComponent<CarController>();
            SetPrivate(controller, "frontLeft", fl);
            SetPrivate(controller, "frontRight", fr);
            SetPrivate(controller, "rearLeft", rl);
            SetPrivate(controller, "rearRight", rr);
            SetPrivate(controller, "frontLeftVisual", fl.transform.GetChild(0));
            SetPrivate(controller, "frontRightVisual", fr.transform.GetChild(0));
            SetPrivate(controller, "rearLeftVisual", rl.transform.GetChild(0));
            SetPrivate(controller, "rearRightVisual", rr.transform.GetChild(0));

            DrivetrainSimulator drivetrain = root.AddComponent<DrivetrainSimulator>();
            drivetrain.Configure(controller);
            controller.ConfigureDrivetrain(drivetrain);
            EngineAssemblyBuilder engineBuilder = root.AddComponent<EngineAssemblyBuilder>();
            engineBuilder.Build(root.transform, drivetrain);
            TechnicalViewController technicalView = root.AddComponent<TechnicalViewController>();
            root.AddComponent<WorkshopModeController>();
            technicalView.Configure(bodyRenderers.ToArray(), engineBuilder.EngineParts);
            VehiclePartCondition[] parts = engineBuilder.PartConditions;
            VehicleWearManager wearManager = root.AddComponent<VehicleWearManager>();
            wearManager.Configure(controller, drivetrain, parts);
            CarMechanicSimulator3D.Diagnostics.TechnicalDiagnostics diagnostics = root.AddComponent<CarMechanicSimulator3D.Diagnostics.TechnicalDiagnostics>();
            diagnostics.Configure(drivetrain, parts);
            return root;
        }

        private WheelCollider CreateWheel(Transform parent, string wheelName, float x, float z)
        {
            GameObject wheelObject = new GameObject(wheelName);
            wheelObject.transform.SetParent(parent);
            wheelObject.transform.localPosition = new Vector3(x, -0.2f, z);
            WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.36f;
            wheel.mass = 20f;
            wheel.suspensionDistance = 0.22f;
            wheel.wheelDampingRate = 1.2f;
            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 35000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.5f;
            wheel.suspensionSpring = spring;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = "Wheel Visual";
            visual.transform.SetParent(wheelObject.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            visual.transform.localScale = new Vector3(0.22f, 0.36f, 0.36f);
            Destroy(visual.GetComponent<Collider>());
            visual.GetComponent<Renderer>().material = MakeMaterial(new Color(0.055f, 0.055f, 0.06f));

            GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name = "Alloy Rim";
            rim.transform.SetParent(visual.transform, false);
            rim.transform.localPosition = Vector3.zero;
            rim.transform.localRotation = Quaternion.identity;
            rim.transform.localScale = new Vector3(0.92f, 0.72f, 0.72f);
            Destroy(rim.GetComponent<Collider>());
            rim.GetComponent<Renderer>().material = MakeMaterial(new Color(0.48f, 0.52f, 0.56f));

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Wheel Hub";
            hub.transform.SetParent(visual.transform, false);
            hub.transform.localPosition = new Vector3(0f, 0f, 0f);
            hub.transform.localRotation = Quaternion.identity;
            hub.transform.localScale = new Vector3(1.02f, 0.22f, 0.22f);
            Destroy(hub.GetComponent<Collider>());
            hub.GetComponent<Renderer>().material = MakeMaterial(new Color(0.18f, 0.2f, 0.22f));
            return wheel;
        }

        private VehiclePartCondition CreatePart(Transform parent, string partName, VehiclePartCondition.PartType type)
        {
            GameObject partObject = new GameObject(partName);
            partObject.transform.SetParent(parent, false);
            VehiclePartCondition condition = partObject.AddComponent<VehiclePartCondition>();
            condition.Configure(type);
            return condition;
        }

        private Camera CreateCamera(Transform target)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                camera = cameraObject.AddComponent<Camera>();
            }
            camera.transform.position = target.position + new Vector3(0f, 4f, -7f);
            FollowCamera follow = camera.GetComponent<FollowCamera>();
            if (follow == null) follow = camera.gameObject.AddComponent<FollowCamera>();
            follow.SetTarget(target);
            return camera;
        }

        private void CreateInterface(GameObject carObject, Camera gameCamera)
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject events = new GameObject("EventSystem");
                events.AddComponent<EventSystem>();
                events.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasObject = new GameObject("Mobile HUD", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            CarController car = carObject.GetComponent<CarController>();
            DrivetrainSimulator drivetrain = carObject.GetComponent<DrivetrainSimulator>();
            VehicleDashboard dashboard = canvasObject.AddComponent<VehicleDashboard>();
            CarMechanicSimulator3D.Diagnostics.TechnicalDiagnostics diagnostics = carObject.GetComponent<CarMechanicSimulator3D.Diagnostics.TechnicalDiagnostics>();
            TechnicalViewController technicalView = carObject.GetComponent<TechnicalViewController>();
            WorkshopModeController workshopMode = carObject.GetComponent<WorkshopModeController>();
            VehicleWearManager vehicleWear = carObject.GetComponent<VehicleWearManager>();

            Text speed = CreateText(canvasObject.transform, "Speed", "0 км/ч",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(300f, 70f), 42);
            Text rpm = CreateText(canvasObject.transform, "RPM", "850 об/мин",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(300f, 48f), 26);
            Text gear = CreateText(canvasObject.transform, "Gear", "1",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(160f, 48f), 30);
            Text temperature = CreateText(canvasObject.transform, "Temperature", "90 °C",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -205f), new Vector2(220f, 42f), 23);
            Text fuel = CreateText(canvasObject.transform, "Fuel", "ТОПЛИВО 42.0 л",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(400f, -365f), new Vector2(280f, 48f), 24);
            dashboard.Configure(car, drivetrain, speed, rpm, gear, temperature, fuel);

            CreateControl(canvasObject.transform, "◀", MobileControlButton.ControlAction.SteerLeft,
                car, drivetrain, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(125f, 115f));
            CreateControl(canvasObject.transform, "▶", MobileControlButton.ControlAction.SteerRight,
                car, drivetrain, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(285f, 115f));
            CreateControl(canvasObject.transform, "BRAKE", MobileControlButton.ControlAction.Brake,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-285f, 115f));
            CreateControl(canvasObject.transform, "GAS", MobileControlButton.ControlAction.Throttle,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-125f, 115f));
            CreateControl(canvasObject.transform, "HANDBRAKE", MobileControlButton.ControlAction.Handbrake,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-125f, 250f), new Vector2(210f, 75f));
            CreateControl(canvasObject.transform, "▲ GEAR", MobileControlButton.ControlAction.ShiftUp,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-355f, 250f), new Vector2(170f, 75f));
            CreateControl(canvasObject.transform, "▼ GEAR", MobileControlButton.ControlAction.ShiftDown,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-545f, 250f), new Vector2(170f, 75f));
            CreateControl(canvasObject.transform, "CLUTCH", MobileControlButton.ControlAction.Clutch,
                car, drivetrain, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-545f, 115f), new Vector2(170f, 75f));

            WorkshopServicePanel servicePanel = canvasObject.AddComponent<WorkshopServicePanel>();
            servicePanel.Configure(vehicleWear == null ? null : vehicleWear.Parts, workshopMode);
            servicePanel.ConfigureDrivetrain(drivetrain);
            WorkshopContractPanel contracts = canvasObject.AddComponent<WorkshopContractPanel>();
            contracts.Configure(vehicleWear == null ? null : vehicleWear.Parts, workshopMode, servicePanel);
            VehicleUpgradePanel upgrades = canvasObject.AddComponent<VehicleUpgradePanel>();
            upgrades.Configure(drivetrain, workshopMode, servicePanel);
            PartInspectionPanel inspectionPanel = canvasObject.AddComponent<PartInspectionPanel>();
            inspectionPanel.ConfigureService(servicePanel);
            inspectionPanel.ConfigureSimulation(drivetrain, car);
            PartInspectionController inspectionController = gameCamera.gameObject.AddComponent<PartInspectionController>();
            inspectionController.Configure(gameCamera, technicalView, inspectionPanel);

            DiagnosticsPanel panel = canvasObject.AddComponent<DiagnosticsPanel>();
            panel.Configure(diagnostics, servicePanel);
            CreateActionButton(canvasObject.transform, "DIAGNOSTICS", new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -245f), new Vector2(240f, 62f),
                panel.ShowReport);
            CreateActionButton(canvasObject.transform, "TECH VIEW", new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -315f), new Vector2(240f, 62f),
                technicalView.ToggleView);

            SimulationTimeController timeController = canvasObject.AddComponent<SimulationTimeController>();
            CreateActionButton(canvasObject.transform, "PAUSE", new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-520f, -70f), new Vector2(130f, 58f), timeController.Pause);
            CreateActionButton(canvasObject.transform, "1x", new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-375f, -70f), new Vector2(100f, 58f), timeController.Resume);
            CreateActionButton(canvasObject.transform, "0.5x", new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-255f, -70f), new Vector2(110f, 58f), timeController.SlowMotion);
            CreateActionButton(canvasObject.transform, "2x", new Vector2(1f, 1f),
                new Vector2(1f, 1f), new Vector2(-125f, -70f), new Vector2(100f, 58f), timeController.FastForward);

            Button modeButton = CreateActionButton(canvasObject.transform, "AUTO MODE", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(150f, -70f), new Vector2(220f, 58f),
                drivetrain.ToggleAutomatic);
            TransmissionModeIndicator modeIndicator = modeButton.gameObject.AddComponent<TransmissionModeIndicator>();
            modeIndicator.Configure(drivetrain, modeButton.GetComponentInChildren<Text>());
            Button engineButton = CreateActionButton(canvasObject.transform, "ENGINE: ON", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(150f, -145f), new Vector2(220f, 58f),
                drivetrain.ToggleEngine);
            EngineStatusIndicator engineIndicator = engineButton.gameObject.AddComponent<EngineStatusIndicator>();
            engineIndicator.Configure(drivetrain, engineButton.GetComponentInChildren<Text>());
            CreateActionButton(canvasObject.transform, "WORKSHOP / TRACK", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(400f, -70f), new Vector2(260f, 58f),
                workshopMode.ToggleWorkshop);
            CreateActionButton(canvasObject.transform, "LIFT UP / DOWN", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(400f, -145f), new Vector2(260f, 58f),
                workshopMode.ToggleLift);
            Text workshopStatusText = CreateText(canvasObject.transform, "Workshop Status",
                "ТЕСТОВАЯ ПЛОЩАДКА", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(400f, -185f), new Vector2(360f, 55f), 16);
            WorkshopStatusIndicator workshopStatus = canvasObject.AddComponent<WorkshopStatusIndicator>();
            workshopStatus.Configure(workshopMode, workshopStatusText);
            CreateActionButton(canvasObject.transform, "SERVICE / PARTS", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(400f, -220f), new Vector2(260f, 58f),
                servicePanel.Open);
            CreateActionButton(canvasObject.transform, "WORKSHOP CONTRACTS", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(400f, -295f), new Vector2(260f, 58f),
                contracts.Open);
            CreateActionButton(canvasObject.transform, "ENGINE / GEARBOX TUNING", new Vector2(0f, 1f),
                new Vector2(0f, 1f), new Vector2(400f, -370f), new Vector2(300f, 58f),
                upgrades.Open);
        }

        private Button CreateActionButton(Transform parent, string caption, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action)
        {
            GameObject buttonObject = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            buttonObject.GetComponent<Image>().color = new Color(0.1f, 0.28f, 0.18f, 0.9f);
            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(action);
            Text label = CreateText(buttonObject.transform, "Label", caption, Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero, 22);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            return button;
        }

        private void CreateControl(Transform parent, string caption, MobileControlButton.ControlAction action,
            CarController car, DrivetrainSimulator drivetrain, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2? size = null)
        {
            GameObject buttonObject = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            Vector2 buttonSize = size ?? new Vector2(135f, 115f);
            rect.sizeDelta = buttonSize;

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.06f, 0.12f, 0.2f, 0.78f);
            Button button = buttonObject.GetComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            MobileControlButton control = buttonObject.AddComponent<MobileControlButton>();
            control.Configure(action, car, drivetrain);

            Text label = CreateText(buttonObject.transform, "Label", caption,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 25);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            label.alignment = TextAnchor.MiddleCenter;
        }

        private Text CreateText(Transform parent, string objectName, string value,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            return text;
        }

        private GameObject CreateBodyPart(Transform parent, string partName, Vector3 localPosition,
            Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = partName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().material = MakeMaterial(color);
            return part;
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void SetPrivate<T>(T target, string fieldName, object value)
        {
            var field = typeof(T).GetField(fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field != null) field.SetValue(target, value);
        }
    }
}