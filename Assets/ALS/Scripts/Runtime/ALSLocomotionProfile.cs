using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// How the character moves on the ground: gait speeds, how long it takes to speed up and slow down, and
    /// how quickly it turns. Swap the profile on <see cref="ALSCharacter"/> to change the feel; edits made in
    /// Play Mode are kept because the profile is an asset.
    /// </summary>
    [CreateAssetMenu(fileName = "ALS_LocomotionProfile", menuName = "ALS/Locomotion Profile", order = 0)]
    public class ALSLocomotionProfile : ScriptableObject
    {
        [Header("Speeds (m/s)")]
        public ALSMovementSettings standing = new ALSMovementSettings(1.5f, 4f, 6.5f);
        public ALSMovementSettings crouching = new ALSMovementSettings(0.9f, 1.5f, 1.5f);

        [Header("Speeding up and slowing down (seconds to cover 90% of the change)")]
        [Tooltip("Time to get up to walking or running speed. Lower feels snappier, higher feels heavier.")]
        [Min(0.02f)] public float accelerationTime = 0.4f;
        [Tooltip("Time to get from running up to sprinting speed.")]
        [Min(0.02f)] public float sprintAccelerationTime = 0.9f;
        [Tooltip("Time to come to a stop from walking or running speed.")]
        [Min(0.02f)] public float decelerationTime = 0.3f;
        [Tooltip("Time to come to a stop from sprinting speed. Longer gives a sliding, weighty stop.")]
        [Min(0.02f)] public float sprintDecelerationTime = 0.6f;
        [Tooltip("Stops are this much quicker for half a second after landing without movement input.")]
        [Range(0.1f, 1f)] public float landingStopScale = 0.5f;

        [Header("Turning (how quickly the body turns toward its movement direction)")]
        [Tooltip("Turn speed while walking. Higher is snappier.")]
        [Min(0f)] public float walkTurnSpeed = 4f;
        [Min(0f)] public float runTurnSpeed = 5f;
        [Tooltip("Turn speed while sprinting. The velocity itself changes direction slowly at this speed, so " +
                 "the body can follow it closely.")]
        [Min(0f)] public float sprintTurnSpeed = 12f;
        [Tooltip("Turn speed when barely moving.")]
        [Min(0f)] public float stoppedTurnSpeed = 0.5f;
        [Tooltip("Turns up to this many times faster while the camera is swung around quickly.")]
        [Min(1f)] public float fastCameraTurnBoost = 3f;

        /// <summary>Settings used when no profile is assigned.</summary>
        public static ALSLocomotionProfile CreateDefault()
        {
            var profile = CreateInstance<ALSLocomotionProfile>();
            profile.name = "ALS_LocomotionProfile (built-in default)";
            profile.hideFlags = HideFlags.DontSave;
            return profile;
        }

        public ALSMovementSettings GetSettings(ALSStance stance)
        {
            return stance == ALSStance.Crouching ? crouching : standing;
        }

        /// <summary>
        /// Turn interpolation speed at a mapped speed (0 = stopped, 1 = walk, 2 = run, 3 = sprint).
        /// </summary>
        public float GetTurnSpeed(float mappedSpeed)
        {
            if (mappedSpeed <= 1f)
            {
                return Mathf.Lerp(stoppedTurnSpeed, walkTurnSpeed, mappedSpeed);
            }
            if (mappedSpeed <= 2f)
            {
                return Mathf.Lerp(walkTurnSpeed, runTurnSpeed, mappedSpeed - 1f);
            }
            return Mathf.Lerp(runTurnSpeed, sprintTurnSpeed, mappedSpeed - 2f);
        }

        /// <summary>Spring half-life for speeding up at a mapped speed (blends to the sprint time above run).</summary>
        public float GetAccelerationHalfLife(float mappedSpeed)
        {
            return ALSMath.HalfLifeFromTime90(Mathf.Lerp(accelerationTime, sprintAccelerationTime,
                Mathf.Clamp01(mappedSpeed - 2f)));
        }

        /// <summary>Spring half-life for slowing down at a mapped speed (blends to the sprint time above run).</summary>
        public float GetDecelerationHalfLife(float mappedSpeed)
        {
            return ALSMath.HalfLifeFromTime90(Mathf.Lerp(decelerationTime, sprintDecelerationTime,
                Mathf.Clamp01(mappedSpeed - 2f)));
        }

        private void OnValidate()
        {
            standing ??= new ALSMovementSettings(1.5f, 4f, 6.5f);
            crouching ??= new ALSMovementSettings(0.9f, 1.5f, 1.5f);
        }
    }
}
