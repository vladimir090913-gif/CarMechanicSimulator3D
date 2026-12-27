using UnityEngine;
using UnityEngine.EventSystems;
using CarMechanicSimulator3D.Simulation;
using CarMechanicSimulator3D.UI;

namespace CarMechanicSimulator3D.Mechanics
{
    public class PartInspectionController : MonoBehaviour
    {
        private Camera viewCamera;
        private TechnicalViewController technicalView;
        private PartInspectionPanel panel;

        public void Configure(Camera cameraToUse, TechnicalViewController view, PartInspectionPanel inspectionPanel)
        {
            viewCamera = cameraToUse;
            technicalView = view;
            panel = inspectionPanel;
        }

        private void Update()
        {
            if (technicalView == null || !technicalView.IsTechnicalView || viewCamera == null) return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                    TryInspect(touch.position, touch.fingerId);
            }
            else if (Input.GetMouseButtonDown(0))
            {
                TryInspect(Input.mousePosition, -1);
            }
        }

        private void TryInspect(Vector2 screenPosition, int pointerId)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(pointerId))
                return;

            Ray ray = viewCamera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

            VehiclePartCondition part = hit.collider.GetComponentInParent<VehiclePartCondition>();
            if (part != null && panel != null)
                panel.Show(part);
        }
    }
}