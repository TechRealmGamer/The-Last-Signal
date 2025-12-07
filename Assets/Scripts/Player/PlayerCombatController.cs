using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TechRealmGamer
{
    public class PlayerCombatController : MonoBehaviour
    {
        [Header("Weapon")]
        public GameObject gunHolstered;
        public GameObject gunInHands;
        public ParticleSystem bulletHitVFX;
        public Image crosshairImage;

        public LayerMask aimColliderLayerMask;

        private ThirdPersonShooterController _shooterController;

        private void Start()
        {
            _shooterController = GetComponent<ThirdPersonShooterController>();
        }

        public void Tick(bool isAiming, bool gunEquipped, bool shooting)
        {
            if (!gunEquipped) return;

            UpdateAimTarget();
        }

        public void EquipGun()
        {
            gunInHands.SetActive(true);
            gunHolstered.SetActive(false);
            StartCoroutine(_shooterController.DisableInput(2f));
        }

        public void HolsterGun()
        {
            gunInHands.SetActive(false);
            gunHolstered.SetActive(true);
            StartCoroutine(_shooterController.DisableInput(3f));
        }

        public void SetCrosshair(bool aiming, bool gunEquipped)
        {
            crosshairImage.enabled = gunEquipped && aiming;
        }

        private void UpdateAimTarget()
        {
            Vector2 screenCenter = new(Screen.width / 2f, Screen.height / 2f);
            if (Physics.Raycast(Camera.main.ScreenPointToRay(screenCenter),
                out RaycastHit hit, 999f, aimColliderLayerMask))
                bulletHitVFX.transform.position = hit.point;
            else
                bulletHitVFX.transform.position =
                    Camera.main.transform.position + Camera.main.transform.forward * 30f;
        }
    }

}
