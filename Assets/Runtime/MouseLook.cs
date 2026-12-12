using UnityEngine;
using UnityEngine.InputSystem;

namespace SoinsPreop
{
    public class MouseLook : MonoBehaviour
    {
        [SerializeField] SimulationManager sim;
        [SerializeField] Transform cameraTransform;
        [SerializeField] float sensitivity = 0.1f;
        [SerializeField] float maxPitch = 80f;

        float _pitch;

        void Awake()
        {
            Guard.Require(this, sim, nameof(sim));
            Guard.Require(this, cameraTransform, nameof(cameraTransform));
        }

        void Start() { LockCursor(true); }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Update()
        {
            if (sim == null || cameraTransform == null || Mouse.current == null) return;

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame && sim.Running) LockCursor(true);
                return;
            }
            if (!sim.Running) return;

            Vector2 d = Mouse.current.delta.ReadValue() * sensitivity;
            transform.Rotate(0f, d.x, 0f);
            _pitch = Mathf.Clamp(_pitch - d.y, -maxPitch, maxPitch);
            cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}
