using UnityEngine;

namespace CarMechanicSimulator3D.Mechanics
{
    public class TechnicalViewController : MonoBehaviour
    {
        private Renderer[] bodyRenderers;
        private GameObject[] engineParts;
        public bool IsTechnicalView { get; private set; }

        public void Configure(Renderer[] body, GameObject[] internals)
        {
            bodyRenderers = body;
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

            if (engineParts != null)
                foreach (GameObject part in engineParts)
                    if (part != null) part.SetActive(enabled);
        }
    }
}