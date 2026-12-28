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
            {
                foreach (Renderer renderer in bodyRenderers)
                    if (renderer != null) renderer.enabled = !enabled;
            }

            if (bodyColliders != null)
            {
                foreach (Collider collider in bodyColliders)
                    if (collider != null) collider.enabled = !enabled;
            }

            if (engineParts == null) return;

            foreach (GameObject part in engineParts)
            {
                if (part == null) continue;

                // Keep the object alive: the service menu may install a removed part
                // while technical view is open. Disabling the GameObject here would
                // leave it invisible after replacement until the view is toggled again.
                if (!part.activeSelf) part.SetActive(true);

                VehiclePartCondition condition = part.GetComponent<VehiclePartCondition>();
                if (condition != null)
                {
                    condition.SetTechnicalViewVisible(enabled);
                    continue;
                }

                Renderer[] renderers = part.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer renderer in renderers)
                    if (renderer != null) renderer.enabled = enabled;

                Collider[] colliders = part.GetComponentsInChildren<Collider>(true);
                foreach (Collider collider in colliders)
                    if (collider != null) collider.enabled = enabled;
            }
        }
    }
}
