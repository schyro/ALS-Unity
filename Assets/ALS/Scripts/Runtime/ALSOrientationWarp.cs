using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// Orientation warping: turns the hips and legs toward the direction the character actually moves, when it
    /// differs from the direction the locomotion clips run in (diagonals between the four directional clips,
    /// the body still turning toward a new direction). The upper body can be turned back so it keeps facing
    /// forward. Add it next to <see cref="ALSCharacter"/>; remove it to turn the feature off.
    /// </summary>
    [AddComponentMenu("ALS/ALS Orientation Warp")]
    [DisallowMultipleComponent]
    public class ALSOrientationWarp : ALSAnimationModule
    {
        [Tooltip("Largest angle (degrees) the legs are turned away from the animated direction.")]
        [Range(0f, 90f)] public float maxAngle = 45f;
        [Tooltip("Time (s) the warp takes to follow a change of direction.")]
        [Min(0.01f)] public float smoothTime = 0.12f;
        [Tooltip("The warp fades in between these ground speeds (m/s).")]
        public float minSpeed = 0.4f;
        public float fullSpeed = 1.5f;
        [Tooltip("How much of the warp the spine turns back, so the chest keeps facing where the body faces " +
                 "(0 = the whole body turns with the legs, 1 = only the legs turn).")]
        [Range(0f, 1f)] public float upperBodyCounterRotation = 0.6f;

        public override int Order => 100;

        /// <summary>Current warp angle in degrees (positive turns the legs to the right).</summary>
        public float WarpAngle => angle;

        private float angle;
        private float angleRate;

        public override void ModifyAnimatedPose(ref ALSLegPose pose, float deltaTime)
        {
            float target = 0f;
            float speed = Character.Speed;
            bool moving = Character.MovementState == ALSMovementState.Grounded &&
                          Character.MovementAction == ALSMovementAction.None &&
                          (Anim.CurrentState == ALSCharacterAnimation.AnimState.Move ||
                           Anim.CurrentState == ALSCharacterAnimation.AnimState.CrouchMove);
            if (moving && speed > minSpeed)
            {
                Vector3 velocity = ALSMath.Flatten(Character.Velocity) / speed;
                target = Mathf.Clamp(Vector3.SignedAngle(pose.travelAxis, velocity, Vector3.up), -maxAngle, maxAngle);
                target *= Mathf.InverseLerp(minSpeed, Mathf.Max(fullSpeed, minSpeed + 0.01f), speed);
            }
            ALSMath.SpringTo(ref angle, ref angleRate, target, ALSMath.HalfLifeFromTime90(smoothTime), deltaTime);
            if (Mathf.Abs(angle) < 0.01f)
            {
                return;
            }

            // Turn the hips and swing the feet around them; the stride then runs along the warped direction.
            Quaternion warp = Quaternion.AngleAxis(angle, Vector3.up);
            Vector3 pivot = pose.bodyPosition;
            pose.bodyRotation = warp * pose.bodyRotation;
            pose.leftFootPosition = pivot + warp * (pose.leftFootPosition - pivot);
            pose.leftFootRotation = warp * pose.leftFootRotation;
            pose.rightFootPosition = pivot + warp * (pose.rightFootPosition - pivot);
            pose.rightFootRotation = warp * pose.rightFootRotation;
            pose.travelAxis = warp * pose.travelAxis;
        }

        public override void ResetPose()
        {
            angle = 0f;
            angleRate = 0f;
        }

        public override void OnPoseLateUpdate(float deltaTime)
        {
            Transform[] spine = Anim.SpineBones;
            float counter = -angle * Anim.FootIKWeight * upperBodyCounterRotation;
            if (spine == null || spine.Length == 0 || Mathf.Abs(counter) < 0.01f)
            {
                return;
            }
            Quaternion step = Quaternion.AngleAxis(counter / spine.Length, Vector3.up);
            foreach (Transform bone in spine)
            {
                bone.rotation = step * bone.rotation;
            }
        }
    }
}
