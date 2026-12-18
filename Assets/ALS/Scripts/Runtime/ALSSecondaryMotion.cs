using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// Procedural secondary motion layered on the animation: banking into turns, a springy follow-through of the
    /// body when speeding up or stopping, the head and chest leading into turns, and breathing while standing.
    /// Every part can be switched off or scaled. Add it next to <see cref="ALSCharacter"/>; remove it to turn
    /// the feature off.
    /// </summary>
    [AddComponentMenu("ALS/ALS Secondary Motion")]
    [DisallowMultipleComponent]
    public class ALSSecondaryMotion : ALSAnimationModule
    {
        [Header("Banking (lean into turns)")]
        public bool banking = true;
        [Tooltip("Share of the physically balanced lean angle for the current turn (1 = like a runner).")]
        [Range(0f, 1.5f)] public float bankAmount = 0.6f;
        [Range(0f, 30f)] public float maxBankAngle = 10f;
        [Min(0.01f)] public float bankSmoothTime = 0.25f;

        [Header("Follow-through (the body sways past the lean and settles)")]
        public bool followThrough = true;
        [Tooltip("Size of the sway relative to the regular acceleration lean.")]
        [Range(0f, 2f)] public float followThroughAmount = 1f;
        [Tooltip("Sway frequency (Hz). Lower feels heavier.")]
        [Range(0.5f, 4f)] public float swayFrequency = 1.6f;
        [Tooltip("1 = no overshoot, lower = more bounce.")]
        [Range(0.1f, 1f)] public float swayDamping = 0.4f;

        [Header("Look into turns (head and chest lead toward the input direction)")]
        public bool lookIntoTurns = true;
        [Range(0f, 60f)] public float maxLeadAngle = 30f;
        [Tooltip("Share of the lead taken by the spine; the head takes the rest.")]
        [Range(0f, 1f)] public float leadSpineShare = 0.4f;
        [Min(0.01f)] public float leadSmoothTime = 0.2f;

        [Header("Breathing (standing still)")]
        public bool breathing = true;
        [Range(4f, 40f)] public float breathsPerMinute = 15f;
        [Tooltip("Chest pitch (degrees) of a breath.")]
        [Range(0f, 5f)] public float breathAmount = 1.2f;

        public override int Order => 200;

        private float bank;
        private float bankRate;
        private float previousVelocityYaw;
        private Vector2 sway;
        private Vector2 swayRate;
        private float lead;
        private float leadRate;
        private float breathPhase;
        private float idleWeight;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (Character != null)
            {
                previousVelocityYaw = Character.LastVelocityYaw;
            }
        }

        public override void ModifyModelTilt(ref Quaternion tilt, ref Vector3 pivot, float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return;
            }
            bool grounded = Character.MovementState == ALSMovementState.Grounded &&
                            Character.MovementAction == ALSMovementAction.None;

            // Banking: the lean angle that balances the turn, atan(v * yaw rate / g).
            float yawRate = Mathf.DeltaAngle(previousVelocityYaw, Character.LastVelocityYaw) / deltaTime * Mathf.Deg2Rad;
            previousVelocityYaw = Character.LastVelocityYaw;
            float bankTarget = 0f;
            if (banking && grounded && Character.Speed > 0.5f)
            {
                bankTarget = Mathf.Atan(Character.Speed * yawRate / 9.81f) * Mathf.Rad2Deg * bankAmount;
                bankTarget = Mathf.Clamp(bankTarget, -maxBankAngle, maxBankAngle);
            }
            ALSMath.SpringTo(ref bank, ref bankRate, bankTarget, ALSMath.HalfLifeFromTime90(bankSmoothTime), deltaTime);

            // Follow-through: a bouncy spring chasing the same lean as the regular one; the difference between
            // the two is the sway past the lean and back.
            Vector2 swayOffset = Vector2.zero;
            if (followThrough)
            {
                Vector2 target = Anim.LeanTarget;
                ALSMath.SpringToUnderdamped(ref sway.x, ref swayRate.x, target.x, swayFrequency, swayDamping, deltaTime);
                ALSMath.SpringToUnderdamped(ref sway.y, ref swayRate.y, target.y, swayFrequency, swayDamping, deltaTime);
                swayOffset = (sway - Anim.LeanAmount) * followThroughAmount;
            }

            float pitch = swayOffset.y * Anim.maxLeanForward;
            float roll = swayOffset.x * Anim.maxLeanSide + bank;
            tilt = Quaternion.Euler(pitch, 0f, -roll) * tilt;
        }

        public override void OnPoseLateUpdate(float deltaTime)
        {
            Transform[] spine = Anim.SpineBones;

            // Lead into turns: while the body still turns toward the input direction, the head and chest are
            // already looking there. Only where the body follows the movement (not while facing the camera).
            float leadTarget = 0f;
            bool followsMovement = !Character.UsesDirectionalMovement && Character.HasMovementInput &&
                                   Character.MovementState == ALSMovementState.Grounded &&
                                   Character.MovementAction == ALSMovementAction.None;
            if (lookIntoTurns && followsMovement)
            {
                leadTarget = Mathf.Clamp(Mathf.DeltaAngle(Character.ActorYaw, Character.LastMovementInputYaw),
                    -maxLeadAngle, maxLeadAngle);
            }
            ALSMath.SpringTo(ref lead, ref leadRate, leadTarget, ALSMath.HalfLifeFromTime90(leadSmoothTime), deltaTime);

            if (Mathf.Abs(lead) > 0.01f)
            {
                float spineYaw = lead * leadSpineShare;
                if (spine != null && spine.Length > 0)
                {
                    Quaternion step = Quaternion.AngleAxis(spineYaw / spine.Length, Vector3.up);
                    foreach (Transform bone in spine)
                    {
                        bone.rotation = step * bone.rotation;
                    }
                }
                Transform head = Anim.HeadBone;
                if (head != null)
                {
                    head.rotation = Quaternion.AngleAxis(lead - spineYaw, Vector3.up) * head.rotation;
                }
            }

            // Breathing: a slow chest rise that fades out as soon as the character moves.
            bool standing = Character.MovementState == ALSMovementState.Grounded &&
                            Character.MovementAction == ALSMovementAction.None && Character.Speed < 0.1f;
            idleWeight = ALSMath.InterpTo(idleWeight, breathing && standing ? 1f : 0f, deltaTime, 3f);
            breathPhase = Mathf.Repeat(breathPhase + deltaTime * breathsPerMinute / 60f, 1f);
            if (idleWeight > 0.001f && spine != null && spine.Length > 0)
            {
                Transform chest = spine[spine.Length - 1];
                Vector3 right = Character.transform.right;
                float breath = (0.5f - 0.5f * Mathf.Cos(breathPhase * 2f * Mathf.PI)) * breathAmount * idleWeight;
                chest.rotation = Quaternion.AngleAxis(-breath, right) * chest.rotation;
            }
        }
    }
}
