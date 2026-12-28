using UnityEngine;

namespace CarMechanicSimulator3D.Mechanics
{
    public class TechnicalViewController : MonoBehaviour
    {
        private Renderer[] bodyRenderers;
        private Collider[] bodyColliders;
        private GameObject[] engineParts;
        public bool IsTechnicalView { get; private set; }

        public void Configure(Renderer[] body, GameObject[] internals)
        {
            bodyRenderers = body;
            bodyColliders = new Collider[body == null ? 0 : body.Length];
            for (int i = 0; i < bodyColliders.Length; i++)
                bodyColliders[i] = body[i] == null ? null : body[i].GetComponent<Collider>();
            engineParts = internals;
            SetTechnicalView(false);
        }

        public void ToggleView() => SetTechnicalView(!IsTechnicalView);

        public void SetTechnicalView(bool enabled)
        {
            IsTechnicalView = enabled;
            if (bodyRenderers != null)
                foreach (Renderer renderer in bodyRenderers)
                    if (renderer != null) renderer.enabled = !enabled;

            if (bodyColliders != null)
                foreach (Collider collider in bodyColliders)
                    if (collider != null) collider.enabled = !enabled;

            if (engineParts != null)
            {
                foreach (GameObject part in engineParts)
                {
                    if (part == null) continue;
                    VehiclePartCondition condition = part.GetComponent<VehiclePartCondition>();
                    // A removed component must remain absent even when technical view is reopened.
                    part.SetActive(enabled && (condition == null || condition.IsInstalled));
                }
            }
        }
    }
}