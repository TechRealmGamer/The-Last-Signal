using UnityEngine;
using Cinemachine;
using StarterAssets;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

public class ThirdPersonShooterController : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera aimVirtualCamera;
    [SerializeField] private Image crosshairImage;
    [SerializeField] private LayerMask aimColliderLayerMask = new LayerMask();
    [SerializeField] private ParticleSystem bulletHitVFX;
    [SerializeField] private GameObject gunHolstered;
    [SerializeField] private GameObject gunInHands;
    [SerializeField] private float aimSensitivity = 0.5f;
    [SerializeField] private float normalSensitivity = 1f;

    private ThirdPersonController _thirdPersonController;
    private StarterAssetsInputs _starterAssetsInputs;
    private Animator _animator;
    private RigBuilder _rigBuilder;

    private bool isAiming = false;

    private void Awake()
    {
        _thirdPersonController = GetComponent<ThirdPersonController>();
        _starterAssetsInputs = GetComponent<StarterAssetsInputs>();
        _animator = GetComponent<Animator>();
        _rigBuilder = GetComponent<RigBuilder>();
    }

    private void OnEnable()
    {
        _starterAssetsInputs.OnAimEvent.AddListener(OnAim);
    }

    private void OnDisable()
    {
        _starterAssetsInputs.OnAimEvent.RemoveListener(OnAim);
    }

    private void Update()
    {
        if (isAiming)
        {
            // Character Rotation Toward Aim Direction
            Vector3 aimDirection = Camera.main.transform.forward;
            aimDirection.y = 0;
            aimDirection.Normalize();
            transform.forward = aimDirection;

            // Aim Target Positioning for Rig Builder
            Vector2 screenCenterPoint = new Vector2(Screen.width / 2, Screen.height / 2);

            if (Physics.Raycast(Camera.main.ScreenPointToRay(screenCenterPoint), out RaycastHit hit, 999f, aimColliderLayerMask))
                bulletHitVFX.transform.position = hit.point;
            else
                bulletHitVFX.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 30f;
        }

        // Set Animator Layer Weight for Aiming Layer
        _animator.SetLayerWeight(1, Mathf.Lerp(_animator.GetLayerWeight(1), isAiming ? 1f : 0f, Time.deltaTime * 10f));
    }

    public void OnAim()
    {
        isAiming = _starterAssetsInputs.aim;

        if (isAiming)
        {
            // Activate Aim Virtual Camera
            aimVirtualCamera.enabled = true;

            // Enable Rig Builder
            _rigBuilder.enabled = true;

            // Switch Guns
            gunHolstered.SetActive(false);
            gunInHands.SetActive(true);

            // Adjust Sensitivity
            _thirdPersonController.SetSensitivity(aimSensitivity);

            // Disable Rotate On Move
            _thirdPersonController.SetRotateOnMove(false);

            // Show Crosshair
            crosshairImage.enabled = true;
        }
        else
        {
            // Deactivate Aim Virtual Camera
            aimVirtualCamera.enabled = false;

            // Disable Rig Builder
            _rigBuilder.enabled = false;

            // Switch Guns
            gunHolstered.SetActive(true);
            gunInHands.SetActive(false);

            // Adjust Sensitivity
            _thirdPersonController.SetSensitivity(normalSensitivity);

            // Enable Rotate On Move
            _thirdPersonController.SetRotateOnMove(true);

            // Hide Crosshair
            crosshairImage.enabled = false;
        }
    }
}
