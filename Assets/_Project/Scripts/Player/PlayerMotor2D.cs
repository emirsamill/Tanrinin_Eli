using TanrininEli.Player.Data;
using UnityEngine;

namespace TanrininEli.Player
{
    /// <summary>
    /// 2D Top-Down yercekimsiz 8 yonlu hareket motoru (Unity 6 linearVelocity API).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMotor2D : MonoBehaviour
    {
        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private PlayerInputReader inputReader;

        private Rigidbody2D _rb;
        private Vector2 _desiredInput;
        private bool _isSprinting;
        private Vector2 _facingDirection = Vector2.down;
        private bool _movementLocked;

        public Vector2 FacingDirection => _facingDirection;
        public Vector2 CurrentVelocity => _rb != null ? _rb.linearVelocity : Vector2.zero;
        public bool IsMoving => CurrentVelocity.sqrMagnitude > 0.01f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            if (inputReader == null)
            {
                inputReader = GetComponent<PlayerInputReader>();
            }
        }

        private void Update()
        {
            if (inputReader == null)
            {
                return;
            }

            SetMoveInput(inputReader.MoveInput, inputReader.IsSprinting);
        }

        private void FixedUpdate()
        {
            ApplyMovement(Time.fixedDeltaTime);
        }

        public void SetMoveInput(Vector2 rawInput, bool sprinting)
        {
            _desiredInput = Vector2.ClampMagnitude(rawInput, 1f);
            _isSprinting = sprinting;

            if (_desiredInput.sqrMagnitude > 0.001f)
            {
                _facingDirection = _desiredInput.normalized;
            }
        }

        public void SetMovementLocked(bool locked)
        {
            _movementLocked = locked;
            if (locked && _rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
            }
        }

        private void ApplyMovement(float fixedDeltaTime)
        {
            if (_rb == null)
            {
                return;
            }

            if (_movementLocked)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            float maxSpeed = stats != null
                ? (_isSprinting ? stats.SprintSpeed : stats.MoveSpeed)
                : (_isSprinting ? 7.5f : 5.0f);
            float accel = stats != null ? stats.Acceleration : 35f;
            float decel = stats != null ? stats.Deceleration : 40f;

            Vector2 targetVelocity = _desiredInput * maxSpeed;
            float rate = _desiredInput.sqrMagnitude > 0.001f ? accel : decel;

            _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, targetVelocity, rate * fixedDeltaTime);
        }
    }
}
