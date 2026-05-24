using System;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Helpers.Collider
{
    public class EnergeticShieldHitEffect : MonoBehaviour
    {
        [SerializeField] MMFeedbacks hitFeedbacks;

        void OnEnable()
        {
            hitFeedbacks?.PlayFeedbacks();
        }
    }
}
