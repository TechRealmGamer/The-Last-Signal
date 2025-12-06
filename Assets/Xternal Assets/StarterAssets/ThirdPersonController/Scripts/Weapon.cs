using Cinemachine;
using StarterAssets;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    private StarterAssetsInputs _starterAssetsInputs;
    private CinemachineImpulseSource _impulseSource;
    private AudioSource _audioSource;

    [SerializeField] private LayerMask shootColliderLayerMask = new LayerMask();
    [SerializeField] private float shootRange = 50f;
    [SerializeField] private float _impulsePower;
    [SerializeField] private ParticleSystem muzzleFlashVFX;
    [SerializeField] private ParticleSystem bulletHitVFX;

    [SerializeField] private AudioClip shootSFX;
    [SerializeField] private AudioClip equipSFX;

    private void Awake()
    {
        _starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        _impulseSource = GetComponent<CinemachineImpulseSource>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _starterAssetsInputs.OnShootEvent.AddListener(OnShoot);
        _audioSource.PlayOneShot(equipSFX);
    }

    private void OnDisable()
    {
        _starterAssetsInputs.OnShootEvent.RemoveListener(OnShoot);
    }

    public void OnShoot()
    {
        if (!_starterAssetsInputs.shoot || !_starterAssetsInputs.aim)
            return;

        // Reset shoot input
        _starterAssetsInputs.shoot = false;

        // Raycast from center of screen
        Vector2 screenCenterPoint = new Vector2(Screen.width / 2, Screen.height / 2);
        Ray ray = Camera.main.ScreenPointToRay(screenCenterPoint);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, shootRange, shootColliderLayerMask))
        {
            // Log the name of the hit collider
            Debug.Log(hit.collider.name);

            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                // Apply damage to enemy & play blood VFX at hit point

            }
            else
            {
                // Handle non-enemy hit (e.g., environment objects)

                // Play bullet hit VFX at hit point
                bulletHitVFX.Play();
            }            
        }

        // Play muzzle flash VFX
        //muzzleFlashVFX.Play();

        // Play shoot SFX
        _audioSource.PlayOneShot(shootSFX);

        ApplyRecoil();
    }

    private void ApplyRecoil()
    {
        Vector3 velocity = new Vector3( Random.Range(-0.1f, 0.1f),
                                        Random.Range(-0.7f, -0.3f),
                                        Random.Range(-0.1f, 0.1f));
        _impulseSource.GenerateImpulseWithVelocity(velocity * _impulsePower);
    }
}
