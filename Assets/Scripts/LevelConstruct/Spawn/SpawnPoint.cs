using EditorScripts;
using OWPData.Structs;
using Sirenix.OdinInspector;
using Structs;
using UnityEngine;

namespace LevelConstruct.Spawn
{
    [RequireComponent(typeof(SpawnCheckpoint))]
    [RequireComponent(typeof(SphereCollider))]
    [DisallowMultipleComponent]
    public class SpawnPoint : MonoBehaviour
    {

        [SerializeField] SpawnInfoEditor spawnInfo;


        public string Id => spawnInfo.SpawnPointId;
        
        public string OverSceneName => spawnInfo.OverSceneName;

        public GameMode Mode => spawnInfo.Mode;
        public Transform Xform => transform;
    }
}
