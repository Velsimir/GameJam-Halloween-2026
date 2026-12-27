using UnityEngine;

namespace Game.Scripts.Services.Audio
{
    public static class AudioPlacement
    {
        public static Vector3 BehindView(Transform view, float coneAngle, float distanceMin, float distanceMax, float verticalScale)
        {
            Vector3 back = -Vector3.ProjectOnPlane(view.forward, Vector3.up);
            if (back.sqrMagnitude < 0.0001f) back = -Vector3.ProjectOnPlane(view.up, Vector3.up);
            if (back.sqrMagnitude < 0.0001f) back = Vector3.back;
            back.Normalize();

            float theta = coneAngle * Mathf.Sqrt(Random.value);
            float phi = Random.value * Mathf.PI * 2f;
            float yaw = theta * Mathf.Cos(phi);
            float pitch = theta * Mathf.Sin(phi) * verticalScale;

            Vector3 direction = Quaternion.LookRotation(back, Vector3.up) * Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
            return view.position + direction * Random.Range(distanceMin, distanceMax);
        }
    }
}
