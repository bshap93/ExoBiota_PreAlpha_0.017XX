using System.Collections.Generic;
using Helpers.Events;
using MoreMountains.Tools;
using UnityEngine;

namespace Manager
{
    public class MaterialsManager : MonoBehaviour, MMEventListener<MaterialsEvent>
    {
        public static MaterialsManager Instance;

        public List<Material> dissolvableMaterials;

        readonly Dictionary<string, Material> _materials = new();
        void Awake()
        {
            if (Instance != null && Instance != this)
                Destroy(gameObject);
            else
                Instance = this;
        }

        void Start()
        {
            foreach (var mat in dissolvableMaterials)
                _materials.TryAdd(mat.name, mat);
        }

        void OnEnable()
        {
            this.MMEventStartListening();
        }

        void OnDisable()
        {
            this.MMEventStopListening();
        }
        public void OnMMEvent(MaterialsEvent eventType)
        {
        }
    }
}
