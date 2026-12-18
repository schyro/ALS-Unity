using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// Foot locking: while an animated foot is planted, it stays where it touched the ground, even when the
    /// body keeps moving or turning (stops, starts, turn in place). The foot is released smoothly once the
    /// animation lifts it. Add it next to <see cref="ALSCharacter"/>; remove it to turn the feature off.
    /// </summary>
    [AddComponentMenu("ALS/ALS Foot Lock")]
    [DisallowMultipleComponent]
    public class ALSFootLock : ALSAnimationModule
    {
        [Tooltip("Feet are locked only below this ground speed (m/s). At running speed the stride matching " +
                 "already keeps the feet still, and a lock would only fight it.")]
        public float maxLockSpeed = 2f;
        [Tooltip("A locked foot is released once the animated foot is this far (m) from it, so the leg never " +
                 "over-stretches.")]
        public float maxLockDistance = 0.35f;
        [Tooltip("A locked foot is released once the animated foot has turned this far (degrees) away from it, " +
                 "so the foot steps around with the body instead of staying twisted against the knee.")]
        [Range(5f, 90f)] public float maxLockAngle = 30f;
        [Tooltip("Time (s) to blend a released foot back to its animated position.")]
        public float releaseTime = 0.18f;
        [Tooltip("A foot released while the animation still has it on the ground lifts this high (m) on its " +
                 "way to the animated position, so it reads as a small step instead of a slide.")]
        public float releaseStepHeight = 0.06f;
        [Tooltip("Keep the rotation of a locked foot too, so it does not twist while the body turns in place.")]
        public bool lockRotation = true;

        public override int Order => 300;

        /// <summary>How strongly (0-1) the left foot is held at its lock position.</summary>
        public float LeftLockAlpha => left.alpha;

        /// <summary>How strongly (0-1) the right foot is held at its lock position.</summary>
        public float RightLockAlpha => right.alpha;

        private FootState left;
        private FootState right;

        private struct FootState
        {
            public bool locked;
            public bool stepping;
            public float alpha;
            public Vector3 position;
            public Quaternion rotation;
        }

        public override void ModifyFinalPose(ref ALSLegPose pose, float deltaTime)
        {
            bool allowed = Character.MovementState == ALSMovementState.Grounded &&
                           Character.MovementAction == ALSMovementAction.None &&
                           Anim.InLocomotionState && Character.Speed < maxLockSpeed;

            // A foot is taken hold of once it is planted, and held while it stays down.
            UpdateFoot(ref left, Anim.LeftFootPlanted && allowed, Anim.LeftFootDown && allowed,
                ref pose.leftFootPosition, ref pose.leftFootRotation, deltaTime);
            UpdateFoot(ref right, Anim.RightFootPlanted && allowed, Anim.RightFootDown && allowed,
                ref pose.rightFootPosition, ref pose.rightFootRotation, deltaTime);
        }

        public override void ResetPose()
        {
            left = default;
            right = default;
        }

        private void UpdateFoot(ref FootState foot, bool planted, bool down, ref Vector3 position, ref Quaternion rotation,
            float dt)
        {
            if (planted && !foot.locked && foot.alpha <= 0f)
            {
                // Lock where the foot is now, so taking hold of it is seamless.
                foot.locked = true;
                foot.alpha = 1f;
                foot.position = position;
                foot.rotation = rotation;
            }
            else if (foot.locked && (!down || Vector3.Distance(foot.position, position) > maxLockDistance ||
                                     YawBetween(foot.rotation, rotation) > maxLockAngle))
            {
                // Released while the animation still has the foot down: step it over instead of sliding it.
                foot.locked = false;
                foot.stepping = down;
            }

            if (!foot.locked && foot.alpha > 0f)
            {
                foot.alpha = releaseTime > 0f ? Mathf.Max(0f, foot.alpha - dt / releaseTime) : 0f;
            }
            if (foot.alpha <= 0f)
            {
                return;
            }

            // Smoothstep the release so the foot eases off the lock.
            float weight = foot.alpha * foot.alpha * (3f - 2f * foot.alpha);
            position = Vector3.Lerp(position, foot.position, weight);
            if (!foot.locked && foot.stepping)
            {
                position += Vector3.up * (releaseStepHeight * Mathf.Sin(foot.alpha * Mathf.PI));
            }
            if (lockRotation)
            {
                rotation = Quaternion.Slerp(rotation, foot.rotation, weight);
            }
        }

        /// <summary>How far (degrees) <paramref name="to"/> is turned from <paramref name="from"/> around the up axis.</summary>
        private static float YawBetween(Quaternion from, Quaternion to)
        {
            Vector3 turned = to * Quaternion.Inverse(from) * Vector3.forward;
            return Vector3.Angle(Vector3.forward, ALSMath.Flatten(turned));
        }
    }
}
