using System;
using UnityEngine;

namespace ALSUnity
{
    /// <summary>Target speeds (m/s) for each gait. Mirrors FALSMovementSettings.</summary>
    [Serializable]
    public class ALSMovementSettings
    {
        public float walkSpeed = 1.65f;
        public float runSpeed = 3.5f;
        public float sprintSpeed = 6f;

        public ALSMovementSettings()
        {
        }

        public ALSMovementSettings(float walk, float run, float sprint)
        {
            walkSpeed = walk;
            runSpeed = run;
            sprintSpeed = sprint;
        }

        public float GetSpeedForGait(ALSGait gait)
        {
            switch (gait)
            {
                case ALSGait.Running:
                    return runSpeed;
                case ALSGait.Sprinting:
                    return sprintSpeed;
                default:
                    return walkSpeed;
            }
        }
    }
}
