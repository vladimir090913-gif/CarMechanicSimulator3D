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
        public string LastActionMessage { get; private set; } = string.Empty;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void ToggleWorkshop()
        {
            if (body == null) body = GetComponent<Rigidbody>();
            if (body == null) return;
            if (body.velocity.magnitude > 1f)
            {
                LastActionMessage = "Сначала полностью остановите автомобиль.";
                return;
            }

            IsInWorkshop = !IsInWorkshop;
            IsLifted = false;
            MoveTo(IsInWorkshop ? workshopPosition : testAreaPosition);
            LastActionMessage = IsInWorkshop ? "Автомобиль перемещён в мастерскую." : "Автомобиль перемещён на тестовую площадку.";
        }

        public void ToggleLift()
        {
            if (!IsInWorkshop || body == null) return;
            if (body.velocity.magnitude > 0.25f)
            {
                LastActionMessage = "Подъёмник можно включить только на неподвижном автомобиле.";
                return;
            }
            float liftHeight = 1.35f;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position += Vector3.up * (IsLifted ? -liftHeight : liftHeight);
            IsLifted = !IsLifted;
            LastActionMessage = IsLifted ? "Автомобиль поднят. Можно снимать детали." : "Автомобиль опущен.";
        }

        public void MoveToWorkshop()
        {
            if (body == null) body = GetComponent<Rigidbody>();
            if (body != null && body.velocity.magnitude > 1f)
            {
                LastActionMessage = "Остановите автомобиль перед въездом в мастерскую.";
                return;
            }
            IsInWorkshop = true;
            IsLifted = false;
            MoveTo(workshopPosition);
            LastActionMessage = "Автомобиль перемещён в мастерскую.";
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