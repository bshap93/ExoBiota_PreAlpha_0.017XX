using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace FirstPersonPlayer.Combat.AINPC
{
    public class EnemyMaterialsController : MonoBehaviour
    {
        static readonly int DissolveAmount = Shader.PropertyToID("_DissolveAmount");
        static readonly int DissolveColor = Shader.PropertyToID("_DissolveColor");

        [Header("Corrosive Effect")] public float dissolveAmountForCorrosiveEffect = 0.35f;
        public Color dissolveColorForCorrosiveEffect;
        public float corrosiveEffectDuration = 0.5f;
        public Ease corrosiveEaseIn = Ease.OutQuad;
        public Ease corrosiveEaseOut = Ease.InQuad;

        readonly List<Material> _instancedMaterials = new();

        Color _originalDissolveColor;

        Tween _corrosiveTween;


        void Awake()
        {
            InstanceAllMaterials();
        }
        void Start()
        {
            // Cache the original dissolve color from the first material so we
            // can restore it when the effect is removed.

        }
        void InstanceAllMaterials()
        {
            var renderers = GetComponentsInChildren<Renderer>(true);

            foreach (var rend in renderers)
                // Reading .materials (NOT .sharedMaterials) creates instances.
                // Assigning them back makes the renderer own those instances.
            {
                rend.materials = rend.materials;
                _instancedMaterials.AddRange(rend.sharedMaterials);
            }


        }

        void OnDestroy()
        {
            _corrosiveTween?.Kill();

            foreach (var mat in _instancedMaterials)
                if (mat != null)
                    Destroy(mat);

            _instancedMaterials.Clear();
        }
        /// <summary>
        /// Tweens _DissolveAmount up and snaps _DissolveColor to the corrosive
        /// color across every material the Dissolver knows about.
        /// Safe to call while already active — kills the previous tween first.
        /// </summary>
        [Button]
        public void ApplyCorrosiveEffect()
        {

            _corrosiveTween?.Kill();

            // Snap the color immediately — no need to lerp it.
            SetDissolveColor(dissolveColorForCorrosiveEffect);



            Debug.Log("Applied  Corrosive Effect");
        }

        /// <summary>
        /// Tweens _DissolveAmount back to 0 and restores the original color
        /// once the tween finishes.
        /// </summary>
        [Button]
        public void RemoveCorrosiveEffect()
        {



            Debug.Log("Removed  Corrosive Effect");
        }

        void SetDissolveAmount(float value)
        {

        }

        void SetDissolveColor(Color color)
        {

        }
    }
}
