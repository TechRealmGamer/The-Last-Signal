using Cinemachine;
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.Animations.Rigging;
using DG.Tweening;

namespace TechRealmGamer
{
    public class Weapon : MonoBehaviour
    {
        private ThirdPersonShooterController _thirdPersonController;
        private PlayerInputController _starterAssetsInputs;
        private CinemachineImpulseSource _impulseSource;
        private AudioSource _audioSource;
        private Animator _animator;

        [Header("Weapon Settings")]
        [SerializeField] private float shootRange = 50f;
        [SerializeField] private int shootDamage = 20;
        [SerializeField] private float fireRate = 30f;
        [SerializeField] private float _recoilImpulsePower = 0.1f;
        [SerializeField] private LayerMask shootColliderLayerMask = new LayerMask();
        [SerializeField] private RigLayer leftHandIK;

        [Header("Ammunition")]
        [SerializeField] private int currentAmmoInMagazine = 30;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private int currentTotalAmmo = 90;
        [SerializeField] private int maxTotalAmmo = 180;

        [Header("VFX")]
        [SerializeField] private ParticleSystem muzzleFlashVFX;
        [SerializeField] private ParticleSystem bulletHitVFX;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip shootSFX;
        [SerializeField] private AudioClip reloadSFX;
        [SerializeField] private AudioClip equipSFX;

        [Header("UI Elements")]
        [SerializeField] private TMP_Text ammoDisplayText;

        private float _timeSinceLastShot;
        private bool _isReloading;

        private void Awake()
        {
            _thirdPersonController = GetComponentInParent<ThirdPersonShooterController>();
            _starterAssetsInputs = GetComponentInParent<PlayerInputController>();
            _animator = GetComponentInParent<Animator>();
            _impulseSource = GetComponent<CinemachineImpulseSource>();
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            UpdateAmmoText();
            UpdateIKState(true);
        }

        private void OnDisable()
        {
            UpdateIKState(false);
        }

        private void Update()
        {
            _timeSinceLastShot += Time.deltaTime;

            bool canShoot =
                !_isReloading &&
                currentAmmoInMagazine > 0 &&
                _starterAssetsInputs.shoot &&
                _timeSinceLastShot >= (1f / fireRate);

            if (canShoot && _thirdPersonController.movement.Grounded)
                Shoot();

            // Auto-reload if magazine is empty or manual reload input
            if ((currentAmmoInMagazine <= 0 && !_isReloading && currentTotalAmmo > 0) || _starterAssetsInputs.reload)
                Reload();

            _animator.SetBool("Shooting", _starterAssetsInputs.shoot && _thirdPersonController.movement.Grounded && !_isReloading && currentAmmoInMagazine > 0);
        }

        public void Shoot()
        {
            _timeSinceLastShot = 0f;
            currentAmmoInMagazine--;
            UpdateAmmoText();

            // Raycast from screen center
            Ray ray = Camera.main.ScreenPointToRay(
                new Vector2(Screen.width * 0.5f, Screen.height * 0.5f));

            if (Physics.Raycast(ray, out RaycastHit hit, shootRange, shootColliderLayerMask))
            {
                Enemy enemy = hit.transform.GetComponentInParent<Enemy>();
                
                if (enemy != null)
                {
                    bool isHeadshot = hit.collider.CompareTag("Head");
                    float damageMultiplier = isHeadshot ? 1000f : Random.Range(0.5f, 1.2f);
                    enemy.TakeDamage(damageMultiplier * shootDamage);
                }

                bulletHitVFX.transform.position = hit.point;
                bulletHitVFX.transform.forward = hit.normal;
                bulletHitVFX.Play();
            }

            //muzzleFlashVFX?.Play();
            _audioSource.PlayOneShot(shootSFX);
            ApplyRecoil();
        }

        public void Reload()
        {
            if (_isReloading ||
                currentAmmoInMagazine == magazineSize ||
                currentTotalAmmo <= 0)
                return;

            StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            _isReloading = true;
            _animator.SetBool("Shooting", false);
            _animator.SetTrigger("Reload");
            _audioSource.PlayOneShot(reloadSFX);
            UpdateIKState(false);

            // ⚠️ Match this with reload animation length
            yield return new WaitForSeconds(3f);

            int ammoNeeded = magazineSize - currentAmmoInMagazine;
            int ammoToReload = Mathf.Min(ammoNeeded, currentTotalAmmo);

            currentAmmoInMagazine += ammoToReload;
            currentTotalAmmo -= ammoToReload;
            UpdateAmmoText();
            UpdateIKState(true);

            _isReloading = false;
        }

        private void ApplyRecoil()
        {
            Vector3 velocity = new Vector3(
                Random.Range(-0.1f, 0.1f),
                Random.Range(-0.7f, -0.3f),
                Random.Range(-0.1f, 0.1f));

            _impulseSource.GenerateImpulseWithVelocity(velocity * _recoilImpulsePower);
        }

        private void UpdateAmmoText()
        {
            ammoDisplayText.text = $"{currentAmmoInMagazine} / {currentTotalAmmo}";
        }

        private void UpdateIKState(bool enabled)
        {
            DOTween.To(() =>
                leftHandIK.rig.weight,
                x => leftHandIK.rig.weight = x,
                enabled ? 1f : 0f, 0.3f);
        }
    }
}
