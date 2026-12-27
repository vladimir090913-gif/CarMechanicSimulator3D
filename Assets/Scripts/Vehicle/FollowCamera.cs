using UnityEngine;

namespace CarMechanicSimulator3D.Vehicle
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 4.2f, -7.5f);
        [SerializeField] private float positionSmooth = 5f;
        [SerializeField] private float lookHeight = 1f;

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * positionSmooth);
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(lookPoint - transform.position), Time.deltaTime * positionSmooth);
        }
    }
}