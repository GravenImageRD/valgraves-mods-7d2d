using UnityEngine;

namespace Valgraves.Common.Extensions
{
    public static class TransformExtensions
    {
        /// <summary>
        /// Gets the scale of a child <see cref="Transform"/> relative to this transform. 
        /// </summary>
        /// <param name="transform">The parent or root transform</param>
        /// <param name="childTransform">The child to get the relative scale of</param>
        /// <returns>The relative scale of the child transform</returns>
        public static Vector3 GetRelativeScale(this Transform transform, Transform childTransform)
        {
            return new Vector3(
                childTransform.lossyScale.x / transform.lossyScale.x,
                childTransform.lossyScale.y / transform.lossyScale.y,
                childTransform.lossyScale.z / transform.lossyScale.z
            );
        }
    }
}