using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

namespace TechRealmGamer
{
    public class Enemy : MonoBehaviour
    {
        [Header("Enemy Settings")]
        [SerializeField] private EnemyState currentState;
        [SerializeField] private float health = 100f;

        [Header("Detection Settings")]
        [SerializeField] private float detectionRange = 20f;
        [SerializeField] private float attackRange = 10f;
        [SerializeField] private float fieldOfView = 120f;

        [Header("Movement Settings")]
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float chaseSpeed = 4f;
        [SerializeField] private Transform[] patrolPoints;

        [Header("Attack Settings")]
        [SerializeField] private float fireRate = 10f;
        [SerializeField] private float damage = 10f;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private float reloadTime = 2f;

        private Animator _animator;
        private NavMeshAgent _navMeshAgent;
        private RigBuilder _rigBuilder;
        private LayerMask _playerLayerMask;
        private static ThirdPersonShooterController _thirdPersonController;

        private int patrolIndex = 0;
        private bool _isPlayerInSight;
        private bool _isPlayerInAttackRange;
        private int _currentAmmoInMagazine;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            _navMeshAgent = GetComponent<NavMeshAgent>();
            _rigBuilder = GetComponent<RigBuilder>();
            _playerLayerMask = LayerMask.GetMask("Player");
            _currentAmmoInMagazine = magazineSize;

            if (_thirdPersonController == null)
                _thirdPersonController = FindFirstObjectByType<ThirdPersonShooterController>();

            StartCoroutine(nameof(Idle));
        }

        private IEnumerator Idle()
        {
            if (patrolPoints.Length > 0)
            {
                StartCoroutine(nameof(Patrol));
            }
            else
            {
                _animator.CrossFade("Idle", 0.1f);
                currentState = EnemyState.Idle;

                while (!_isPlayerInAttackRange && !_isPlayerInSight)
                {
                    yield return new WaitForSeconds(0.2f);
                    CheckIfPlayerIsInSightOrAttackRange();
                }

                if (_isPlayerInAttackRange)
                    StartCoroutine(nameof(Attack));
                else if (_isPlayerInSight)
                    StartCoroutine(nameof(Chase));
            }
        }

        private IEnumerator Patrol()
        {
            _animator.CrossFade("Walk", 0.1f);
            currentState = EnemyState.Patrol;
            _navMeshAgent.speed = patrolSpeed;
            _navMeshAgent.isStopped = false;

            while (!_isPlayerInAttackRange && !_isPlayerInSight)
            {
                _navMeshAgent.SetDestination(patrolPoints[patrolIndex].position);
                yield return new WaitForSeconds(0.2f);
                CheckIfPlayerIsInSightOrAttackRange();

                // Move to next patrol point if reached current one, then wait for 2 seconds before moving again
                if (Vector3.Distance(transform.position, patrolPoints[patrolIndex].position) < 0.5f)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    _navMeshAgent.speed = 0f;
                    _navMeshAgent.isStopped = true;
                    _animator.CrossFade("Idle", 0.25f);
                    yield return new WaitForSeconds(2f);
                    break;
                }
            }

            if (_isPlayerInAttackRange)
                StartCoroutine(nameof(Attack));
            else if (_isPlayerInSight)
                StartCoroutine(nameof(Chase));
            else
                StartCoroutine(nameof(Patrol));
        }

        private IEnumerator Chase()
        {
            _animator.CrossFade("Run", 0.1f);
            currentState = EnemyState.Chase;

            _navMeshAgent.speed = chaseSpeed;

            while (!_isPlayerInAttackRange)
            {
                _navMeshAgent.SetDestination(_thirdPersonController.transform.position);
                yield return new WaitForSeconds(0.2f);
                CheckIfPlayerIsInSightOrAttackRange();
            }

            if (_isPlayerInAttackRange)
                StartCoroutine(nameof(Attack));
            else
                StartCoroutine(nameof(Idle));
        }

        private IEnumerator Attack()
        {
            currentState = EnemyState.Attack;
            _navMeshAgent.isStopped = true;

            while (_isPlayerInSight)
            {
                transform.LookAt(new Vector3(_thirdPersonController.transform.position.x, transform.position.y, _thirdPersonController.transform.position.z));
                if(_currentAmmoInMagazine <= 0)
                {
                    // Reload logic
                    _animator.CrossFade("Reload", 0.1f);
                    _rigBuilder.enabled = false;
                    yield return new WaitForSeconds(reloadTime);
                    _rigBuilder.enabled = true;
                    _currentAmmoInMagazine = magazineSize;
                }
                Shoot();
                yield return new WaitForSeconds(1f / fireRate);
                CheckIfPlayerIsInSightOrAttackRange();
            }
            _navMeshAgent.isStopped = false;

            StartCoroutine(nameof(Chase));
        }

        private IEnumerator Death()
        {
            _animator.CrossFade("Death", 0.1f);
            currentState = EnemyState.Death;
            _navMeshAgent.isStopped = true;
            Destroy(_navMeshAgent);
            Destroy(_rigBuilder);

            // Disable collider and other components if necessary
            Collider enemyCollider = GetComponent<Collider>();
            if (enemyCollider != null)
                enemyCollider.enabled = false;

            yield return new WaitForSeconds(5f); // Wait for death animation to finish
            Destroy(gameObject);
        }

        private void CheckIfPlayerIsInSightOrAttackRange()
        {
            Vector3 directionToPlayer = _thirdPersonController.transform.position - transform.position;
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            if (directionToPlayer.magnitude <= detectionRange && angleToPlayer <= fieldOfView / 2)
            {
                RaycastHit hit;
                if (Physics.Raycast(transform.position + Vector3.up, directionToPlayer.normalized, out hit, detectionRange, _playerLayerMask))
                {
                    if (hit.collider.gameObject.CompareTag("Player"))
                    {
                        _isPlayerInSight = true;
                        _isPlayerInAttackRange = directionToPlayer.magnitude <= attackRange;
                        return;
                    }
                }
            }
            _isPlayerInSight = false;
            _isPlayerInAttackRange = false;
        }

        public void TakeDamage(float damage)
        {
            // Implement damage logic here
            health -= damage;
            if (health <= 0)
            {
                currentState = EnemyState.Death;
                StopAllCoroutines();
                StartCoroutine(nameof(Death));
            }
            else if (_isPlayerInSight)
            {
                // Optional: React to being hit (e.g., play hit animation)

                StopAllCoroutines();
                StartCoroutine(nameof(Chase));
            }
        }

        public void Shoot()
        {
            _animator.CrossFade("Shoot", 0.1f);

            _currentAmmoInMagazine--;

            float probabilityToHit = 0.5f; // 80% chance to hit

            if (Random.value <= probabilityToHit)
            {
                _thirdPersonController.TakeDamage(Random.value * damage);
            }
        }
    }

    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Death
    }
}
