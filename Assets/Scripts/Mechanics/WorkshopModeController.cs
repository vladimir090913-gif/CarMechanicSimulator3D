using UnityEngine;

namespace CarMechanicSimulator3D.Mechanics
{
    [RequireComponent(typeof(Rigidbody))]
    public class WorkshopModeController : MonoBehaviour
    {
        [SerializeField] private Vector3 testAreaPosition = Vector3.zero;
        [SerializeField] private Vector3 workshopPosition = new Vector3(25f, 0.65f, 0f);

        private Rigidbody body;
        public bool IsInWorkshop { get; private set; }
        public bool IsLifted { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void ToggleWorkshop()
        {
            IsInWorkshop = !IsInWorkshop;
            IsLifted = false;
            MoveTo(IsInWorkshop ? workshopPosition : testAreaPosition);
        }

        public void ToggleLift()
        {
            if (!IsInWorkshop || body == null) return;
            float liftHeight = 1.35f;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position += Vector3.up * (IsLifted ? -liftHeight : liftHeight);
            IsLifted = !IsLifted;
        }

        public void MoveToWorkshop()
        {
            IsInWorkshop = true;
            MoveTo(workshopPosition);
        }

        private void MoveTo(Vector3 position)
        {
            if (body == null) body = GetComponent<Rigidbody>();
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = position;
            body.rotation = Quaternion.identity;
        }
    }
}