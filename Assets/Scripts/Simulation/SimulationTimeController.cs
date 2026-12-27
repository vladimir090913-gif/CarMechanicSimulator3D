using UnityEngine;

namespace CarMechanicSimulator3D.Simulation
{
    public class SimulationTimeController : MonoBehaviour
    {
        [SerializeField] private float slowMotionScale = 0.35f;
        [SerializeField] private float fastForwardScale = 2f;

        public void Pause() => Time.timeScale = 0f;
        public void Resume() => Time.timeScale = 1f;
        public void SlowMotion() => Time.timeScale = Mathf.Clamp(slowMotionScale, 0.1f, 1f);
        public void FastForward() => Time.timeScale = Mathf.Clamp(fastForwardScale, 1f, 3f);

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}