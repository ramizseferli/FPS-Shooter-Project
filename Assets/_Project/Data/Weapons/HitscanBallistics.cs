using UnityEngine;

namespace RS.Weapons
{
    public class HitscanBallistics : MonoBehaviour
    {
        [SerializeField] private WeaponSystem weaponSystem;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Debug & Feedback")]
        [SerializeField] private bool drawDebugRay = true;
        [SerializeField] private float debugRayDuration = 0.4f;
        [SerializeField] private bool logHits = true;
        [SerializeField] private GameObject optionalImpactPrefab;

        private void OnEnable()
        {
            if (weaponSystem != null)
                weaponSystem.OnFired += HandleFired;
        }

        private void OnDisable()
        {
            if (weaponSystem != null)
                weaponSystem.OnFired -= HandleFired;
        }

        private void HandleFired(WeaponData data, bool isAiming)
        {
            if (data == null || aimCamera == null) return;

            float spreadDeg = isAiming ? data.adsSpreadDegrees : data.hipSpreadDegrees;
            float spreadRad = Mathf.Tan(spreadDeg * Mathf.Deg2Rad);
            int pellets = Mathf.Max(1, data.pelletsPerShot);

            Transform camTr = aimCamera.transform;
            Vector3 muzzlePos = (weaponSystem.CurrentView != null && weaponSystem.CurrentView.MuzzlePoint != null)
                ? weaponSystem.CurrentView.MuzzlePoint.position
                : camTr.position;

            for (int i = 0; i < pellets; i++)
            {
                Vector2 rand = Random.insideUnitCircle * spreadRad;
                Vector3 dir = (camTr.forward + camTr.right * rand.x + camTr.up * rand.y).normalized;
                Ray ray = new Ray(camTr.position, dir);

                Vector3 endPoint = ray.GetPoint(data.range);

                if (Physics.Raycast(ray, out RaycastHit hit, data.range, hitMask, QueryTriggerInteraction.Ignore))
                {
                    endPoint = hit.point;

                    if (logHits)
                        Debug.Log($"[Hit] {hit.collider.name} | Məsafə: {hit.distance:F1}m | Zərər: {data.damage}");

                    if (hit.rigidbody != null && !hit.rigidbody.isKinematic && data.impactForce > 0f)
                    {
                        Vector3 forceDir = (ray.direction + Vector3.up * 0.25f).normalized;
                        hit.rigidbody.AddForceAtPosition(forceDir * data.impactForce, hit.point, ForceMode.Impulse);
                    }

                    if (optionalImpactPrefab != null)
                    {
                        GameObject fx = Instantiate(optionalImpactPrefab, hit.point + hit.normal * 0.005f,
                                                    Quaternion.LookRotation(hit.normal));
                        Destroy(fx, 4f);
                    }
                }

                if (drawDebugRay)
                {
                    Debug.DrawLine(muzzlePos, endPoint, Color.yellow, debugRayDuration);
                }
            }
        }
    }
}