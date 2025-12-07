using Cinemachine;
using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TechRealmGamer
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    public class ThirdPersonShooterController : MonoBehaviour
    {
        [Header("References")]
        public PlayerMovementController movement;
        public PlayerCameraController cameraController;
        public PlayerCombatController combat;
        public PlayerAnimationController animationController;

        private PlayerInputController _inputs;

        public bool IsGunEquipped { get; private set; }
        public bool IsAiming { get; private set; }

        private void Awake()
        {
            _inputs = GetComponent<PlayerInputController>();
        }

        private void OnEnable()
        {
            _inputs.OnAimEvent.AddListener(OnAimStateChanged);
        }

        private void OnDisable()
        {
            _inputs.OnAimEvent.RemoveListener(OnAimStateChanged);
        }

        private void Update()
        {
            movement.Tick();
            combat.Tick(IsAiming, IsGunEquipped, _inputs.shoot);
        }

        private void LateUpdate()
        {
            cameraController.LateTick();
        }

        private void OnAimStateChanged()
        {
            IsAiming = _inputs.aim;

            movement.SetAiming(IsAiming);
            cameraController.SetAiming(IsAiming);
            animationController.SetAiming(IsAiming, IsGunEquipped);
            combat.SetCrosshair(IsAiming, IsGunEquipped);
        }

        public void EquipGun()
        {
            IsGunEquipped = true;
            combat.EquipGun();
            animationController.EquipGun();
        }

        public void HolsterGun()
        {
            IsGunEquipped = false;
            combat.HolsterGun();
            animationController.HolsterGun();
        }

        public IEnumerator DisableInput(float duration)
        {
            PlayerInput input = GetComponent<PlayerInput>();
            input.enabled = false;
            yield return new WaitForSeconds(duration);
            input.enabled = true;
        }
    }
}
