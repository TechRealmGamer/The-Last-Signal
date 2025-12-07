using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TechRealmGamer
{
    public class PlayerCameraController : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private CinemachineVirtualCamera virtualCamera;

        public GameObject CinemachineCameraTarget;
        public float TopClamp;
        public float BottomClamp;
        public float CameraAngleOverride;
        public bool LockCameraPosition;

        [Tooltip("How fast the character turns to face movement direction")]
        public float sensitivity = 1.0f;

        private Cinemachine3rdPersonFollow _follow;
        private PlayerInput _playerInput;
        private PlayerInputController _inputs;

        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        private const float _threshold = 0.01f;
        private bool IsCurrentDeviceMouse { get { return _playerInput.currentControlScheme == "KeyboardMouse"; } }

        private void Awake()
        {
            _follow = virtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
            _playerInput = GetComponent<PlayerInput>();
            _inputs = GetComponent<PlayerInputController>();
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
        }

        public void LateTick()
        {
            CameraRotation();
        }

        public void SetAiming(bool aiming)
        {
            DOTween.To(() => virtualCamera.m_Lens.FieldOfView,
                x => virtualCamera.m_Lens.FieldOfView = x,
                aiming ? 30f : 40f, 0.5f);

            DOTween.To(() => _follow.CameraDistance,
                x => _follow.CameraDistance = x,
                aiming ? 2f : 4f, 0.5f);
        }

        private void CameraRotation()
        {
            // if there is an input and camera position is not fixed
            if (_inputs.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                //Don't multiply mouse input by Time.deltaTime;
                float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;

                _cinemachineTargetYaw += _inputs.look.x * deltaTimeMultiplier * sensitivity;
                _cinemachineTargetPitch += _inputs.look.y * deltaTimeMultiplier * sensitivity;
            }

            // clamp our rotations so our values are limited 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine will follow this target
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }
    }

}
