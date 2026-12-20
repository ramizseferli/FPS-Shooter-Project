using UnityEngine;

namespace RS.Weapons
{
    public class WeaponMechanicalPart : MonoBehaviour
    {
        [Header("Slide / Bolt Travel")]
        [Tooltip("Bu obyektin local oxları ilə geri getmə məsafəsi. Məs: (0, 0, -0.05) və ya (-0.06, 0, 0)")]
        [SerializeField] private Vector3 localRecoilOffset = new Vector3(0f, 0f, -0.05f);
        [Tooltip("Yerinə qayıtma müddəti (saniyə). Pistol slide: ~0.055, Rifle bolt: ~0.07")]
        [SerializeField] private float returnDuration = 0.055f;

        [Header("Empty Lock (Məs: Pistol Slide-Lock)")]
        [SerializeField] private bool lockBackOnEmpty = true;

        private Vector3 _defaultLocalPos;
        private Vector3 _recoilStartPos;
        private float _returnElapsed;
        private bool _isReturning;
        private bool _isLockedBack;

        private void Awake()
        {
            _defaultLocalPos = transform.localPosition;
        }

        public void Kick(bool isEmptyAfterShot)
        {
            _isLockedBack = lockBackOnEmpty && isEmptyAfterShot;
            transform.localPosition = _defaultLocalPos + localRecoilOffset;
            _recoilStartPos = transform.localPosition;
            _returnElapsed = 0f;
            _isReturning = !_isLockedBack;
        }

        public void ReleaseLock()
        {
            if (!_isLockedBack) return;
            _isLockedBack = false;
            _recoilStartPos = transform.localPosition;
            _returnElapsed = 0f;
            _isReturning = true;
        }

        public void ResetImmediate()
        {
            _isLockedBack = false;
            _isReturning = false;
            transform.localPosition = _defaultLocalPos;
        }

        private void Update()
        {
            if (_isLockedBack || !_isReturning) return;

            if (returnDuration <= 0.001f)
            {
                transform.localPosition = _defaultLocalPos;
                _isReturning = false;
                return;
            }

            _returnElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_returnElapsed / returnDuration);
            transform.localPosition = Vector3.Lerp(_recoilStartPos, _defaultLocalPos, t);

            if (t >= 1f)
            {
                _isReturning = false;
            }
        }
    }
}