using UnityEngine;

namespace FirstPersonPlayer.Combat.AINPC
{
    public class EnergyShieldCollider : MonoBehaviour
    {
        [Header("Shield Setup")]
        public CapsuleCollider energyShieldCollider;
        public GameObject shieldCirclePrefab;

        [Header("Settings")]
        [Tooltip("How long the spawned particle effect lives before being destroyed.")]
        public float effectLifetime = 2f;

        [Tooltip("Small offset to push the effect outward so it sits on the shield surface.")]
        public float surfaceOffset = 0.05f;

        void Start()
        {
            if (energyShieldCollider == null)
                energyShieldCollider = GetComponent<CapsuleCollider>();

            // if (energyShieldCollider != null)
            //     energyShieldCollider.isTrigger = true;
        }

        /// <summary>
        /// Raycasts against the shield capsule collider to find where the
        /// attack ray pierces the shield surface, then spawns the particle
        /// effect at that point facing outward.
        ///
        /// Returns true if the shield absorbed the hit (effect was spawned).
        /// </summary>
        public bool TryAbsorbHit(Ray attackRay, float range)
        {
            if (shieldCirclePrefab == null || energyShieldCollider == null)
                return true; // Shield exists but has no prefab — still block the damage

            // Collider.Raycast works on triggers too, giving us the exact
            // surface intersection point and normal on the capsule.
            if (energyShieldCollider.Raycast(attackRay, out var shieldHit, range))
            {
                Vector3 spawnPos = shieldHit.point + shieldHit.normal * surfaceOffset;
                Quaternion spawnRot = Quaternion.LookRotation(shieldHit.normal);

                GameObject effect = Instantiate(shieldCirclePrefab, spawnPos, spawnRot);
                effect.transform.SetParent(transform); // Moves with NPC
                Destroy(effect, effectLifetime);
            }
            else
            {
                // Ray didn't geometrically hit the capsule (e.g. origin is
                // inside the shield radius). Fall back to closest-point.
                SpawnEffectFallback(attackRay.origin);
            }

            return true;
        }

        /// <summary>
        /// Fallback when Collider.Raycast misses (origin inside the shield).
        /// Projects outward from the shield center toward the attack origin.
        /// </summary>
        void SpawnEffectFallback(Vector3 attackOrigin)
        {
            if (shieldCirclePrefab == null || energyShieldCollider == null) return;

            Vector3 shieldCenter = energyShieldCollider.transform.TransformPoint(energyShieldCollider.center);
            Vector3 closestPoint = energyShieldCollider.ClosestPoint(attackOrigin);
            Vector3 outward = (closestPoint - shieldCenter).normalized;

            Vector3 spawnPos = closestPoint + outward * surfaceOffset;
            Quaternion spawnRot = Quaternion.LookRotation(outward);

            GameObject effect = Instantiate(shieldCirclePrefab, spawnPos, spawnRot);
            effect.transform.SetParent(transform);
            Destroy(effect, effectLifetime);
        }
    }
}