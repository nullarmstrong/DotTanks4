using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace SecuredSpace.Important.Raven
{
    public static class MathUtil
    {
        private const float TWO_PI = 6.283185f;
        public static bool allowUnsafeCode = true;
        
        // Изменено: Quat -> Quaternion
        public static unsafe Quaternion AddScaledVector(Quaternion q, Vector3 v, float scale)
        {
            // Изменено: .x, .y, .z -> .X, .Y, .Z
            float num = v.X * scale;
            float num2 = v.Y * scale;
            float num3 = v.Z * scale;
            // Изменено: .x, .y, .z, .w -> .X, .Y, .Z, .W
            float num4 = ((-q.X * num) - (q.Y * num2)) - (q.Z * num3);
            float num5 = ((num * q.W) + (num2 * q.Z)) - (num3 * q.Y);
            float num6 = ((num2 * q.W) + (num3 * q.X)) - (num * q.Z);
            float num7 = ((num3 * q.W) + (num * q.Y)) - (num2 * q.X);
            Quaternion quaternion = new Quaternion(q.X + (0.5f * num5), q.Y + (0.5f * num6), q.Z + (0.5f * num7), q.W + (0.5f * num4));
            // Изменено: .x, .y, .z, .w -> .X, .Y, .Z, .W
            float f = (((quaternion.W * quaternion.W) + (quaternion.X * quaternion.X)) + (quaternion.Y * quaternion.Y)) + (quaternion.Z * quaternion.Z);
            if (f == 0f)
            {
                quaternion.W = 1f;
            }
            else
            {
                f = 1f / Mathf.Sqrt(f);
                // Изменено: Quat* -> Quaternion*
                Quaternion* quaternionPtr1 = &quaternion;
                quaternionPtr1->W *= f; // .w -> .W
                Quaternion* quaternionPtr2 = &quaternion;
                quaternionPtr2->X *= f; // .x -> .X
                Quaternion* quaternionPtr3 = &quaternion;
                quaternionPtr3->Y *= f; // .y -> .Y
                Quaternion* quaternionPtr4 = &quaternion;
                quaternionPtr4->Z *= f; // .z -> .Z
            }
            return quaternion;
        }

        public static float ClampAngle(float radians)
        {
            radians = radians % 6.283185f;
            return ClampAngleFast(radians);
        }

        public static float ClampAngle180(float degrees) =>
            (((degrees % 360f) + 540f) % 360f) - 180f;

        public static float ClampAngleFast(float radians) =>
            (radians >= -3.141593f) ? ((radians <= 3.141593f) ? radians : (radians - 6.283185f)) : (6.283185f + radians);

        public static System.Numerics.Matrix4x4 FromAxisAngle(Vector3 axis, float angle)
        {
            float num = Mathf.Cos(angle);
            float num2 = Mathf.Sin(angle);
            float num3 = 1f - num;
            // Изменено: .x, .y, .z -> .X, .Y, .Z
            float x = axis.X;
            float y = axis.Y;
            float z = axis.Z;
            return new System.Numerics.Matrix4x4
            {
                M11 = ((num3 * x) * x) + num,
                M12 = ((num3 * x) * y) - (z * num2),
                M13 = ((num3 * x) * z) + (y * num2),
                M21 = ((num3 * x) * y) + (z * num2),
                M22 = ((num3 * y) * y) + num,
                M23 = ((num3 * y) * z) - (x * num2),
                M31 = ((num3 * x) * z) - (y * num2),
                M32 = ((num3 * y) * z) + (x * num2),
                M33 = ((num3 * z) * z) + num
            };
        }

        public static int GetBitValue(int value, int bitIndex) =>
            (value >> (bitIndex & 0x1f)) & 1;

        public static Vector3 GetEulerAngles(System.Numerics.Matrix4x4 m)
        {
            Vector3 vector;
            if ((-1f < m.M31) && (m.M31 < 1f))
            {
                vector = new Vector3(Mathf.Atan2(m.M32, m.M33), -Mathf.Asin(m.M31), Mathf.Atan2(m.M21, m.M11));
            }
            else
            {
                vector = new Vector3(0f, 0.5f * ((m.M31 > -1f) ? -3.141593f : 3.141593f), Mathf.Atan2(-m.M12, m.M22));
            }
            return (vector * 57.29578f);
        }

        // ... (LocalPositionToWorldPosition закомментирован)

        public static bool NearlyEqual(float a, float b, float epsilon) =>
            Mathf.Abs((float)(a - b)) < epsilon;

        public static bool NearlyEqual(Vector3 a, Vector3 b, float epsilon) =>
            // Изменено: .x, .y, .z -> .X, .Y, .Z
            (NearlyEqual(a.X, b.X, epsilon) && NearlyEqual(a.Y, b.Y, epsilon)) && NearlyEqual(a.Z, b.Z, epsilon);

        public static System.Numerics.Matrix4x4 SetRotationMatrix(Vector3 eulerAngles)
        {
            // Изменено: .x, .y, .z -> .X, .Y, .Z
            float num = Mathf.Cos(eulerAngles.X);
            float num2 = Mathf.Sin(eulerAngles.X);
            float num3 = Mathf.Cos(eulerAngles.Y);
            float num4 = Mathf.Sin(eulerAngles.Y);
            float num5 = Mathf.Cos(eulerAngles.Z);
            float num6 = Mathf.Sin(eulerAngles.Z);
            float num7 = num5 * num4;
            float num8 = num6 * num4;
            return new System.Numerics.Matrix4x4
            {
                M11 = num5 * num3,
                M12 = (num7 * num2) - (num6 * num),
                M13 = (num7 * num) + (num6 * num2),
                M21 = num6 * num3,
                M22 = (num8 * num2) + (num5 * num),
                M23 = (num8 * num) - (num5 * num2),
                M31 = -num4,
                M32 = num3 * num2,
                M33 = num3 * num
            };
        }

        public static float Sign(float value) =>
            (value >= 0f) ? ((value <= 0f) ? 0f : 1f) : -1f;

        public static float SignEpsilon(float value, float eps) =>
            (value >= -eps) ? ((value <= eps) ? 0f : 1f) : -1f;

        public static float Snap(float value, float snapValue, float epsilon) =>
            ((value <= (snapValue - epsilon)) || (value >= (snapValue + epsilon))) ? value : snapValue;

        // public static Vector3 WorldPositionToLocalPosition(Vector3 position, Spatial gameObject) =>
        //     gameObject.transform.worldToLocalMatrix.MultiplyPoint3x4(position);
    }

}
