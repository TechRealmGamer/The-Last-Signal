using DG.Tweening;
using UnityEngine;

namespace TechRealmGamer
{
    public class PlayerAnimationController : MonoBehaviour
    {
        private Animator _animator;

        // animation IDs
        [HideInInspector] public int animIDSpeed;
        [HideInInspector] public int animIDGrounded;
        [HideInInspector] public int animIDJump;
        [HideInInspector] public int animIDFreeFall;
        [HideInInspector] public int animIDMotionSpeed;
        [HideInInspector] public int animIdHolsterGun;
        [HideInInspector] public int animIDEquipGun;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            AssignAnimationIDs();
        }

        private void AssignAnimationIDs()
        {
            animIDSpeed = Animator.StringToHash("Speed");
            animIDGrounded = Animator.StringToHash("Grounded");
            animIDJump = Animator.StringToHash("Jump");
            animIDFreeFall = Animator.StringToHash("FreeFall");
            animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
            animIdHolsterGun = Animator.StringToHash("Rifle Holster");
            animIDEquipGun = Animator.StringToHash("Rifle Equip");
        }

        public void EquipGun()
        {
            _animator.SetLayerWeight(1, 1f);
            _animator.CrossFade(animIDEquipGun, 0.25f, 1);
        }

        public void HolsterGun()
        {
            _animator.SetLayerWeight(1, 0f);
            _animator.SetLayerWeight(2, 0f);
            _animator.CrossFade(animIdHolsterGun, 0.25f, 0);
        }

        public void SetAiming(bool aiming, bool gunEquipped)
        {
            if (!gunEquipped) return;
            DOTween.To(() =>
                _animator.GetLayerWeight(2),
                x => _animator.SetLayerWeight(2, x),
                aiming ? 1f : 0f, 0.25f);
        }
    }

}
