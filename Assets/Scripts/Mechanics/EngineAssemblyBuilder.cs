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
        private Transform driveshaft;

        public GameObject[] EngineParts => parts.ToArray();
        public VehiclePartCondition[] PartConditions => partConditions.ToArray();

        public void Build(Transform parent, DrivetrainSimulator simulator)
        {
            drivetrain = simulator;
            parts.Clear();
            partConditions.Clear();
            pistons.Clear();

            for (int wheel = 0; wheel < 4; wheel++)
            {
                float side = (wheel % 2 == 0) ? -1f : 1f;
                float axle = wheel < 2 ? 1.25f : -1.25f;
                GameObject tire = AddPart(PrimitiveType.Cylinder, "Tire " + (wheel + 1),
                    new Vector3(side * 1.0f, -0.18f, axle),
                    new Vector3(0.34f, 0.18f, 0.34f), new Color(0.055f, 0.06f, 0.065f));
                tire.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                GameObject rotor = AddPart(PrimitiveType.Cylinder, "Brake Disc " + (wheel + 1),
                    new Vector3(side * 0.78f, -0.18f, axle),
                    new Vector3(0.10f, 0.27f, 0.27f), new Color(0.48f, 0.5f, 0.53f));
                rotor.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                AddPart(PrimitiveType.Cube, "Brake Caliper " + (wheel + 1),
                    new Vector3(side * 0.82f, -0.12f, axle + 0.18f),
                    new Vector3(0.16f, 0.28f, 0.18f), new Color(0.72f, 0.12f, 0.06f));
                GameObject strut = AddPart(PrimitiveType.Cylinder, "Suspension Strut " + (wheel + 1),
                    new Vector3(side * 0.72f, 0.18f, axle),
                    new Vector3(0.08f, 0.42f, 0.08f), new Color(0.2f, 0.23f, 0.26f));
                strut.transform.localRotation = Quaternion.Euler(0f, 0f, 18f * side);
                AddPart(PrimitiveType.Cube, "Suspension Control Arm " + (wheel + 1),
                    new Vector3(side * 0.68f, -0.22f, axle),
                    new Vector3(0.42f, 0.08f, 0.16f), new Color(0.32f, 0.34f, 0.37f));
            }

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

            GameObject clutch = AddPart(PrimitiveType.Cylinder, "Clutch Assembly", new Vector3(0f, 0.25f, 0.13f),
                new Vector3(0.08f, 0.27f, 0.27f), new Color(0.18f, 0.2f, 0.22f));
            clutch.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            GameObject shaft = AddPart(PrimitiveType.Cylinder, "Driveshaft", new Vector3(0f, 0.15f, -0.75f),
                new Vector3(0.07f, 0.62f, 0.07f), new Color(0.45f, 0.47f, 0.49f));
            shaft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            driveshaft = shaft.transform;

            AddPart(PrimitiveType.Sphere, "Differential", new Vector3(0f, 0.12f, -1.32f),
                new Vector3(0.48f, 0.32f, 0.48f), new Color(0.34f, 0.36f, 0.38f));
            AddPart(PrimitiveType.Cube, "Oil Pan", new Vector3(0f, 0.12f, 0.78f),
                new Vector3(0.78f, 0.16f, 0.78f), new Color(0.12f, 0.14f, 0.16f));
            AddPart(PrimitiveType.Cylinder, "Oil Filter", new Vector3(-0.55f, 0.32f, 0.82f),
                new Vector3(0.1f, 0.18f, 0.1f), new Color(0.78f, 0.12f, 0.08f));
            AddPart(PrimitiveType.Cube, "Fuel Rail", new Vector3(0.43f, 0.92f, 0.8f),
                new Vector3(0.12f, 0.08f, 0.72f), new Color(0.56f, 0.58f, 0.6f));
            AddPart(PrimitiveType.Cube, "Fuel Tank", new Vector3(0f, 0.1f, -1.45f),
                new Vector3(0.72f, 0.22f, 0.55f), new Color(0.18f, 0.2f, 0.22f));
            AddPart(PrimitiveType.Cylinder, "Exhaust Pipe", new Vector3(0.55f, 0.12f, -0.8f),
                new Vector3(0.07f, 0.55f, 0.07f), new Color(0.35f, 0.36f, 0.38f)).transform.localRotation =
                Quaternion.Euler(90f, 0f, 0f);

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
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) partCollider.isTrigger = true;
            Renderer renderer = part.GetComponent<Renderer>();
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            renderer.material = new Material(shader) { color = color };
            parts.Add(part);
            VehiclePartCondition condition = part.AddComponent<VehiclePartCondition>();
            VehiclePartCondition.PartType type = VehiclePartCondition.PartType.Engine;
            if (partName.Contains("Tire")) type = VehiclePartCondition.PartType.Tires;
            else if (partName.Contains("Brake")) type = VehiclePartCondition.PartType.Brakes;
            else if (partName.Contains("Suspension")) type = VehiclePartCondition.PartType.Suspension;
            else if (partName.Contains("Gearbox") || partName.Contains("Driveshaft") || partName.Contains("Differential")) type = VehiclePartCondition.PartType.Gearbox;
            else if (partName.Contains("Clutch")) type = VehiclePartCondition.PartType.Clutch;
            else if (partName.Contains("Oil")) type = VehiclePartCondition.PartType.Lubrication;
            else if (partName.Contains("Fuel")) type = VehiclePartCondition.PartType.FuelSystem;
            else if (partName.Contains("Radiator")) type = VehiclePartCondition.PartType.Cooling;
            else if (partName.Contains("Battery")) type = VehiclePartCondition.PartType.Electrical;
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
            if (driveshaft != null) driveshaft.Rotate(Vector3.up, degrees * 0.25f, Space.Self);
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