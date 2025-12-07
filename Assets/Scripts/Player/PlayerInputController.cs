using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace TechRealmGamer
{
    public class PlayerInputController : MonoBehaviour
    {
        public static PlayerInputController Instance { get; private set; }

        [Header("Character Input Values")]
        public Vector2 move;
        public Vector2 look;
        public bool jump;
        public bool sprint;
        public bool aim;
        public bool shoot;
        public bool reload;

        [Header("Movement Settings")]
        public bool analogMovement;

        [Header("Mouse Cursor Settings")]
        public bool cursorLocked = true;
        public bool cursorInputForLook = true;

        public UnityEvent OnAimEvent;
        public UnityEvent OnShootEvent;
        public UnityEvent OnJumpEvent;
        public UnityEvent OnSprintEvent;
        public UnityEvent OnReloadEvent;

        private void Awake()
        {
            // Ensure only one instance of PlayerInputManager exists (Singleton pattern)
            if (Instance != null && Instance != this)
                Destroy(this.gameObject);

            Instance = this;
        }

#if ENABLE_INPUT_SYSTEM
        public void OnMove(InputValue value)
        {
            MoveInput(value.Get<Vector2>());
        }

        public void OnLook(InputValue value)
        {
            if (cursorInputForLook)
            {
                LookInput(value.Get<Vector2>());
            }
        }

        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed);
            OnJumpEvent.Invoke();
        }

        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed);
            OnSprintEvent.Invoke();
        }

        public void OnAim(InputValue value)
        {
            AimInput(value.isPressed);
            OnAimEvent.Invoke();
        }

        public void OnShoot(InputValue value)
        {
            ShootInput(value.isPressed);
            OnShootEvent.Invoke();
        }

        public void OnReload(InputValue value)
        {
            ReloadInput(value.isPressed);
            OnReloadEvent.Invoke();
        }
#endif

        #region Methods
        public void MoveInput(Vector2 newMoveDirection)
        {
            move = newMoveDirection;
        }

        public void LookInput(Vector2 newLookDirection)
        {
            look = newLookDirection;
        }

        public void JumpInput(bool newJumpState)
        {
            jump = newJumpState;
        }

        public void SprintInput(bool newSprintState)
        {
            sprint = newSprintState;
        }

        public void AimInput(bool newAimState)
        {
            aim = newAimState;
        }

        public void ShootInput(bool newShootState)
        {
            shoot = newShootState;
        }

        public void ReloadInput(bool newReloadState)
        {
            reload = newReloadState;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SetCursorState(cursorLocked);
        }

        private void SetCursorState(bool newState)
        {
            Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
        }
        #endregion
    }

}