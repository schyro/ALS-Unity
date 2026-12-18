using UnityEngine;

namespace ALSUnity
{
    /// <summary>
    /// Unity equivalents of the Unreal FMath / ALSMathLibrary helpers the locomotion logic relies on.
    /// Angles are yaw degrees, distances are metres.
    /// </summary>
    public static class ALSMath
    {
        // FMath::FInterpTo
        public static float InterpTo(float current, float target, float deltaTime, float speed)
        {
            if (speed <= 0f)
            {
                return target;
            }
            float dist = target - current;
            if (dist * dist < 1e-8f)
            {
                return target;
            }
            return current + dist * Mathf.Clamp01(deltaTime * speed);
        }

        // FMath::VInterpTo
        public static Vector3 InterpTo(Vector3 current, Vector3 target, float deltaTime, float speed)
        {
            if (speed <= 0f)
            {
                return target;
            }
            Vector3 dist = target - current;
            if (dist.sqrMagnitude < 1e-8f)
            {
                return target;
            }
            return current + dist * Mathf.Clamp01(deltaTime * speed);
        }

        // FMath::RInterpTo for a single axis
        public static float AngleInterpTo(float current, float target, float deltaTime, float speed)
        {
            if (speed <= 0f)
            {
                return target;
            }
            float delta = Mathf.DeltaAngle(current, target);
            if (Mathf.Abs(delta) < 1e-4f)
            {
                return target;
            }
            return current + delta * Mathf.Clamp01(deltaTime * speed);
        }

        // FMath::RInterpConstantTo for a single axis (speed in degrees per second)
        public static float AngleInterpConstantTo(float current, float target, float deltaTime, float speed)
        {
            if (deltaTime == 0f)
            {
                return current;
            }
            if (speed <= 0f)
            {
                return target;
            }
            float delta = Mathf.DeltaAngle(current, target);
            float step = deltaTime * speed;
            return current + Mathf.Clamp(delta, -step, step);
        }

        public static Quaternion InterpTo(Quaternion current, Quaternion target, float deltaTime, float speed)
        {
            if (speed <= 0f)
            {
                return target;
            }
            return Quaternion.Slerp(current, target, Mathf.Clamp01(deltaTime * speed));
        }

        // ------------------------------------------------------------------------------------------
        // Critically damped springs (exact solution, see theorangeduck.com "Spring-It-On"). They reach the
        // target without overshoot, ease in and out, and give the same result at any frame rate.
        // ------------------------------------------------------------------------------------------

        /// <summary>
        /// Time a critically damped spring starting at rest takes to cover 90% of a change, in half-lives
        /// ((1 + x) e^-x = 0.1 solved for x, divided by the damping 2 ln 2).
        /// </summary>
        public const float Spring90PercentInHalfLives = 2.807f;

        /// <summary>Half-life (s) of a spring that covers 90% of a change from rest in <paramref name="seconds"/>.</summary>
        public static float HalfLifeFromTime90(float seconds)
        {
            return Mathf.Max(1e-4f, seconds) / Spring90PercentInHalfLives;
        }

        /// <summary>Damping factor y of a spring with the given half-life (the decay is e^(-y t)).</summary>
        public static float SpringDamping(float halfLife)
        {
            return 2f * 0.69314718f / Mathf.Max(1e-5f, halfLife);
        }

        /// <summary>
        /// Moves <paramref name="value"/> toward <paramref name="target"/> with a critically damped spring.
        /// <paramref name="rate"/> is the spring's own rate of change and must be kept between calls.
        /// </summary>
        public static void SpringTo(ref Vector3 value, ref Vector3 rate, Vector3 target, float halfLife, float deltaTime)
        {
            float y = SpringDamping(halfLife);
            Vector3 j0 = value - target;
            Vector3 j1 = rate + j0 * y;
            float eydt = Mathf.Exp(-y * deltaTime);
            value = eydt * (j0 + j1 * deltaTime) + target;
            rate = eydt * (rate - j1 * y * deltaTime);
        }

        /// <inheritdoc cref="SpringTo(ref Vector3, ref Vector3, Vector3, float, float)"/>
        public static void SpringTo(ref float value, ref float rate, float target, float halfLife, float deltaTime)
        {
            float y = SpringDamping(halfLife);
            float j0 = value - target;
            float j1 = rate + j0 * y;
            float eydt = Mathf.Exp(-y * deltaTime);
            value = eydt * (j0 + j1 * deltaTime) + target;
            rate = eydt * (rate - j1 * y * deltaTime);
        }

        /// <summary>
        /// Damped spring that may overshoot. <paramref name="frequency"/> is in Hz and <paramref name="dampingRatio"/>
        /// is 1 for no overshoot and lower for more bounce. Stable at any frame rate (semi-implicit, sub-stepped).
        /// </summary>
        public static void SpringToUnderdamped(ref float value, ref float rate, float target, float frequency,
            float dampingRatio, float deltaTime)
        {
            float omega = 2f * Mathf.PI * Mathf.Max(0.01f, frequency);
            int steps = Mathf.Max(1, Mathf.CeilToInt(deltaTime / (1f / 120f)));
            float h = deltaTime / steps;
            for (int i = 0; i < steps; i++)
            {
                float acceleration = omega * omega * (target - value) - 2f * dampingRatio * omega * rate;
                rate += acceleration * h;
                value += rate * h;
            }
        }

        // FMath::GetMappedRangeValueClamped
        public static float MapRangeClamped(float inA, float inB, float outA, float outB, float value)
        {
            return Mathf.Lerp(outA, outB, Mathf.InverseLerp(inA, inB, value));
        }

        /// <summary>Yaw (degrees) of a direction on the ground plane.</summary>
        public static float YawOf(Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }

        public static Vector3 DirectionOfYaw(float yaw)
        {
            float rad = yaw * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        }

        public static Vector3 Flatten(Vector3 v)
        {
            v.y = 0f;
            return v;
        }

        // UALSMathLibrary::AngleInRange
        public static bool AngleInRange(float angle, float minAngle, float maxAngle, float buffer, bool increaseBuffer)
        {
            if (increaseBuffer)
            {
                return angle >= minAngle - buffer && angle <= maxAngle + buffer;
            }
            return angle >= minAngle + buffer && angle <= maxAngle - buffer;
        }

        // UALSMathLibrary::CalculateQuadrant
        public static ALSMovementDirection CalculateQuadrant(ALSMovementDirection current, float frThreshold,
            float flThreshold, float brThreshold, float blThreshold, float buffer, float angle)
        {
            if (AngleInRange(angle, flThreshold, frThreshold, buffer,
                    current != ALSMovementDirection.Forward && current != ALSMovementDirection.Backward))
            {
                return ALSMovementDirection.Forward;
            }

            if (AngleInRange(angle, frThreshold, brThreshold, buffer,
                    current != ALSMovementDirection.Right && current != ALSMovementDirection.Left))
            {
                return ALSMovementDirection.Right;
            }

            if (AngleInRange(angle, blThreshold, flThreshold, buffer,
                    current != ALSMovementDirection.Right && current != ALSMovementDirection.Left))
            {
                return ALSMovementDirection.Left;
            }

            return ALSMovementDirection.Backward;
        }

        /// <summary>Piecewise-linear curve from (time, value) pairs.</summary>
        public static AnimationCurve LinearCurve(params float[] timeValuePairs)
        {
            var curve = new AnimationCurve();
            for (int i = 0; i + 1 < timeValuePairs.Length; i += 2)
            {
                curve.AddKey(new Keyframe(timeValuePairs[i], timeValuePairs[i + 1]));
            }
            for (int i = 0; i < curve.length; i++)
            {
                Keyframe key = curve[i];
                key.inTangent = i > 0 ? Slope(curve[i - 1], key) : 0f;
                key.outTangent = i < curve.length - 1 ? Slope(key, curve[i + 1]) : 0f;
                curve.MoveKey(i, key);
            }
            return curve;
        }

        /// <summary>Smooth (auto tangent) curve from (time, value) pairs.</summary>
        public static AnimationCurve SmoothCurve(params float[] timeValuePairs)
        {
            var curve = new AnimationCurve();
            for (int i = 0; i + 1 < timeValuePairs.Length; i += 2)
            {
                curve.AddKey(new Keyframe(timeValuePairs[i], timeValuePairs[i + 1]));
            }
            for (int i = 0; i < curve.length; i++)
            {
                curve.SmoothTangents(i, 0f);
            }
            return curve;
        }

        /// <summary>Curve with flat tangents on every key (ease in / ease out between keys).</summary>
        public static AnimationCurve EaseCurve(params float[] timeValuePairs)
        {
            var curve = new AnimationCurve();
            for (int i = 0; i + 1 < timeValuePairs.Length; i += 2)
            {
                curve.AddKey(new Keyframe(timeValuePairs[i], timeValuePairs[i + 1], 0f, 0f));
            }
            return curve;
        }

        private static float Slope(Keyframe a, Keyframe b)
        {
            float dt = b.time - a.time;
            return dt > 1e-6f ? (b.value - a.value) / dt : 0f;
        }
    }
}
