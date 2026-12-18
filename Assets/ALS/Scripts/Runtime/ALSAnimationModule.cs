using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// Leg and hip pose handed through the foot IK pass. Positions and rotations are in world space.
    /// </summary>
    public struct ALSLegPose
    {
        public Vector3 bodyPosition;
        public Quaternion bodyRotation;
        public Vector3 leftFootPosition;
        public Quaternion leftFootRotation;
        public Vector3 rightFootPosition;
        public Quaternion rightFootRotation;

        /// <summary>Ground direction the feet travel along in the current locomotion blend (unit length).</summary>
        public Vector3 travelAxis;
    }

    /// <summary>
    /// Base class of the optional animation features (foot lock, orientation warping, secondary motion).
    /// Add a module next to <see cref="ALSCharacter"/> to turn the feature on, remove or disable it to turn it
    /// off. <see cref="ALSCharacterAnimation"/> calls the hooks in <see cref="Order"/> and owns the final write
    /// to the Animator, so modules never fight over the IK goals.
    /// </summary>
    public abstract class ALSAnimationModule : MonoBehaviour
    {
        protected ALSCharacter Character { get; private set; }
        protected ALSCharacterAnimation Anim { get; private set; }

        /// <summary>Lower runs first in every hook.</summary>
        public virtual int Order => 0;

        protected virtual void OnEnable()
        {
            Character = GetComponentInParent<ALSCharacter>();
            Anim = Character != null ? Character.GetComponentInChildren<ALSCharacterAnimation>() : null;
            if (Anim != null)
            {
                Anim.RegisterModule(this);
            }
        }

        protected virtual void OnDisable()
        {
            if (Anim != null)
            {
                Anim.UnregisterModule(this);
            }
        }

        /// <summary>Changes the animated leg pose before stride scaling and ground adaptation.</summary>
        public virtual void ModifyAnimatedPose(ref ALSLegPose pose, float deltaTime)
        {
        }

        /// <summary>Changes the finished leg pose right before it is written to the Animator.</summary>
        public virtual void ModifyFinalPose(ref ALSLegPose pose, float deltaTime)
        {
        }

        /// <summary>Called when the foot IK fades out (actions, air, ragdoll); clear any held pose state.</summary>
        public virtual void ResetPose()
        {
        }

        /// <summary>Adds to the tilt of the visual model (rotation around <paramref name="pivot"/>, local space).</summary>
        public virtual void ModifyModelTilt(ref Quaternion tilt, ref Vector3 pivot, float deltaTime)
        {
        }

        /// <summary>Runs in LateUpdate after the Animator has written the pose and before the head look.</summary>
        public virtual void OnPoseLateUpdate(float deltaTime)
        {
        }
    }
}
