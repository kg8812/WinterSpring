using Spine.Unity;
using UnityEngine;

namespace Apis.Utilities
{

    public class CustomBoneFollower : BoneFollower
    {
        public Vector3 offset;
    
        public new void LateUpdate()
        {
            base.LateUpdate();
            transform.localPosition += offset;
        }
    }
}
