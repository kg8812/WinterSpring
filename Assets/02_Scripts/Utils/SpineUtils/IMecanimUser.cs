using Spine.Unity;
using UnityEngine;

namespace Apis.Utilities
{
    public interface IMecanimUser
    {
        public Transform SkeletonTrans { get; set; }
        public SkeletonMecanim Mecanim { get; set; }
    }
}