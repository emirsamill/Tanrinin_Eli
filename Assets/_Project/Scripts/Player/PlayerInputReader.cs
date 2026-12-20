using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TanrininEli.Player
{
    /// <summary>
    /// Unity Input System (InputSystem_Actions) uzerinden oyuncu girdilerini okur ve sade olaylara donusturur.
    /// </summary>
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string playerActionMapName = "Player";

        private InputActionMap _playerMap;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private InputAction _attackAction;
        private InputAction _interactAction;

        public Vector2 MoveInput => _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
        public bool IsSprinting => _sprintAction != null && _sprintAction.IsPressed();

        public event Action AttackPressed;
        public event Action InteractPressed;

        private void Awake()
        {
            BindActions();
        }

        private void OnEnable()
        {
            if (_playerMap == null)
            {
                BindActions();
            }

            if (_attackAction != null)
            {
                _attackAction.performed += HandleAttackPerformed;
            }

            if (_interactAction != null)
            {
                _interactAction.performed += HandleInteractPerformed;
            }

            _playerMap?.Enable();
        }

        private void OnDisable()
        {
            if (_attackAction != null)
            {
                _attackAction.performed -= HandleAttackPerformed;
            }

            if (_interactAction != null)
            {
                _interactAction.performed -= HandleInteractPerformed;
            }

            _playerMap?.Disable();
        }

        private void BindActions()
        {
            if (inputActions == null)
            {
                return;
            }

            _playerMap = inputActions.FindActionMap(playerActionMapName, throwIfNotFound: false);
            if (_playerMap == null)
            {
                Debug.LogWarning($"[PlayerInputReader] ActionMap '{playerActionMapName}' bulunamadi.", this);
                return;
            }

            _moveAction = _playerMap.FindAction("Move", throwIfNotFound: false);
            _sprintAction = _playerMap.FindAction("Sprint", throwIfNotFound: false);
            _attackAction = _playerMap.FindAction("Attack", throwIfNotFound: false);
            _interactAction = _playerMap.FindAction("Interact", throwIfNotFound: false);
        }

        private void HandleAttackPerformed(InputAction.CallbackContext _)
        {
            AttackPressed?.Invoke();
        }

        private void HandleInteractPerformed(InputAction.CallbackContext _)
        {
            InteractPressed?.Invoke();
        }
    }
}
