// REVIVAL: stands in for spine-unity's SkeletonUtilityBone in "follow" mode (the port has no spine-unity runtime).
// A child of a KvSkeleton with this component gets the named bone's local pose every frame (position x/y, rotation,
// scale x/y), as SkeletonUtilityBone did; the GameObject hierarchy mirrors the bone hierarchy (SkeletonUtility built it
// that way), so local values are enough. KvSkeleton finds these components and drives them; this one only holds the name.
// tools/native_import.py puts it where the ripped prefabs had SkeletonUtilityBone (keeping `boneName`).
using UnityEngine;

namespace Revival.Game
{
    [DisallowMultipleComponent]
    public class KvBoneFollower : MonoBehaviour
    {
        public string boneName;
    }
}
