using UnityEngine;
using UnityEngine.InputSystem;

namespace SoinsPreop
{
    
    [RequireComponent(typeof(CharacterController))]
    public class FPSInput : MonoBehaviour
    {
        [SerializeField] SimulationManager sim;
        [SerializeField] float speed = 3f;
        [SerializeField] float gravity = -9.81f;

        CharacterController _cc;
        float _vy;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            Guard.Require(this, sim, nameof(sim));
        }

        void Update()
        {
            float x = 0f, z = 0f;
            Keyboard kb = Keyboard.current;
            if (kb != null && sim != null && sim.Running)
            {
                x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
                z = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
            }

            if (_cc.isGrounded && _vy < 0f) _vy = -2f;
            _vy += gravity * Time.deltaTime;

            Vector3 move = Vector3.ClampMagnitude(transform.right * x + transform.forward * z, 1f) * speed;
            move.y = _vy;
            _cc.Move(move * Time.deltaTime);
        }
    }
}
