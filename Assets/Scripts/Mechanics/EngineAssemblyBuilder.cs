using System.Collections.Generic;
using UnityEngine;
using CarMechanicSimulator3D.Simulation;

namespace CarMechanicSimulator3D.Mechanics
{
    public class EngineAssemblyBuilder : MonoBehaviour
    {
        [SerializeField] private DrivetrainSimulator drivetrain;
        private Transform crankshaft;
        private Transform pulley;
        private readonly List<GameObject> parts = new List<GameObject>();
        private readonly List<VehiclePartCondition> partConditions = new List<VehiclePartCondition>();
        private readonly List<Transform> pistons = new List<Transform>();

        public GameObject[] EngineParts => parts.ToArray();
        public VehiclePartCondition[] PartConditions => partConditions.ToArray();

        public void Build(Transform parent, DrivetrainSimulator simulator)
        {
            drivetrain = simulator;
            parts.Clear();
            partConditions.Clear();
            pistons.Clear();

            AddPart(PrimitiveType.Cube, "Engine Block", new Vector3(0f, 0.45f, 0.78f),
                new Vector3(0.9f, 0.48f, 0.95f), new Color(0.16f, 0.18f, 0.2f));
            AddPart(PrimitiveType.Cube, "Cylinder Head", new Vector3(0f, 0.77f, 0.78f),
                new Vector3(0.94f, 0.18f, 0.98f), new Color(0.58f, 0.6f, 0.62f));

            for (int i = 0; i < 4; i++)
            {
                float z = 0.42f + i * 0.23f;
                GameObject piston = AddPart(PrimitiveType.Cylinder, "Piston " + (i + 1), new Vector3(0f, 0.67f, z),
                    new Vector3(0.16f, 0.12f, 0.16f), new Color(0.72f, 0.68f, 0.48f));
                pistons.Add(piston.transform);
            }

            GameObject crank = AddPart(PrimitiveType.Cylinder, "Crankshaft", new Vector3(0f, 0.25f, 0.78f),
                new Vector3(0.12f, 0.58f, 0.12f), new Color(0.38f, 0.4f, 0.43f));
            crank.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            crankshaft = crank.transform;

            GameObject flywheel = AddPart(PrimitiveType.Cylinder, "Flywheel", new Vector3(0f, 0.25f, 0.22f),
                new Vector3(0.08f, 0.32f, 0.32f), new Color(0.28f, 0.3f, 0.32f));
            flywheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            GameObject gearbox = AddPart(PrimitiveType.Cube, "Gearbox Housing", new Vector3(0f, 0.28f, -0.05f),
                new Vector3(0.82f, 0.55f, 0.55f), new Color(0.42f, 0.44f, 0.46f));
            GameObject radiator = AddPart(PrimitiveType.Cube, "Radiator", new Vector3(0f, 0.42f, 1.48f),
                new Vector3(1.05f, 0.58f, 0.16f), new Color(0.18f, 0.24f, 0.28f));
            AddPart(PrimitiveType.Cube, "Battery", new Vector3(-0.62f, 0.38f, 0.1f),
                new Vector3(0.32f, 0.42f, 0.38f), new Color(0.12f, 0.16f, 0.14f));
            GameObject pulleyObject = AddPart(PrimitiveType.Cylinder, "Drive Pulley", new Vector3(0f, 0.35f, 1.28f),
                new Vector3(0.08f, 0.24f, 0.24f), new Color(0.12f, 0.12f, 0.13f));
            pulleyObject.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            pulley = pulleyObject.transform;

            AddPart(PrimitiveType.Cube, "Air Intake", new Vector3(0.45f, 0.88f, 0.82f),
                new Vector3(0.22f, 0.12f, 0.65f), new Color(0.1f, 0.12f, 0.14f));
            AddPart(PrimitiveType.Cylinder, "Exhaust Manifold", new Vector3(0.52f, 0.35f, 0.78f),
                new Vector3(0.09f, 0.45f, 0.09f), new Color(0.42f, 0.24f, 0.12f));

            foreach (GameObject part in parts) part.SetActive(false);
        }

        private GameObject AddPart(PrimitiveType primitive, string partName, Vector3 position,
            Vector3 scale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(primitive);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            renderer.material = new Material(shader) { color = color };
            parts.Add(part);
            VehiclePartCondition condition = part.AddComponent<VehiclePartCondition>();
            VehiclePartCondition.PartType type = VehiclePartCondition.PartType.Engine;
            if (partName.Contains("Gearbox")) type = VehiclePartCondition.PartType.Gearbox;
            else if (partName.Contains("Radiator")) type = VehiclePartCondition.PartType.Cooling;
            else if (partName.Contains("Battery")) type = VehiclePartCondition.PartType.FuelSystem;
            else if (partName.Contains("Exhaust")) type = VehiclePartCondition.PartType.Exhaust;
            condition.Configure(type);
            partConditions.Add(condition);
            return part;
        }

        private void Update()
        {
            float rpm = drivetrain == null ? 850f : drivetrain.EngineRpm;
            float degrees = rpm * 6f * Time.deltaTime;
            if (crankshaft != null) crankshaft.Rotate(Vector3.right, degrees, Space.Self);
            if (pulley != null) pulley.Rotate(Vector3.right, degrees, Space.Self);
            for (int i = 0; i < pistons.Count; i++)
            {
                float phase = Time.time * rpm * 0.105f + i * Mathf.PI;
                Vector3 position = pistons[i].localPosition;
                position.y = 0.67f + Mathf.Sin(phase) * 0.055f;
                pistons[i].localPosition = position;
            }
        }
    }
}