using UnityEngine;

namespace Game.Scripts.ECS.Extensions
{
    public static class LineOfSight
    {
        public static bool CanSee(Transform eye, Transform target, Renderer renderer, float maxDistance, float viewAngle,
            Transform ignoreRoot, RaycastHit[] buffer)
        {
            Vector3 origin = eye.position;
            Vector3 point = renderer != null ? renderer.bounds.center : target.position;
            Vector3 toPoint = point - origin;
            float distance = toPoint.magnitude;

            if (distance > maxDistance || distance < 0.01f)
                return false;

            if (Vector3.Angle(eye.forward, toPoint) > viewAngle)
                return false;

            int count = Physics.RaycastNonAlloc(origin, toPoint / distance, buffer, distance, ~0, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Transform other = buffer[i].collider.transform;

                if (other.IsChildOf(target) || target.IsChildOf(other))
                    continue;

                if (ignoreRoot != null && other.IsChildOf(ignoreRoot))
                    continue;

                return false;
            }

            return true;
        }
    }
}
