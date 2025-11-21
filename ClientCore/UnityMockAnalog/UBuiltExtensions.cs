using System.CodeDom;
using CrossGodot;
using Godot;
using UnityMockAnalog.Physics;

public static class UBuiltExtensions
{
    // public static Vector3 GetPointVelocity(this RigidBody3D rigidbody, Vector3 rel_pos) {
	// 	return rigidbody.LinearVelocity + rigidbody.AngularVelocity.Cross(rel_pos - PhysicsServer.BodyGetDirectState(rigidbody.GetRid()).CenterOfMass);
	// }

    // public static Vector3 GetPointVelocity(this ProxyRigidbody rigidbody, Vector3 rel_pos) {
	// 	return rigidbody.LinearVelocity + rigidbody.AngularVelocity.Cross(rel_pos - rigidbody.CenterOfMass);
	// }

    public static SizeBounds Size(this ConcavePolygonShape3D concave)
    {
        var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        foreach (var vertex in concave.Data)
        {
            min = Vector3U.Min(min, vertex);
            max = Vector3U.Max(max, vertex);
        }

        var size = new SizeBounds(){min = min, max = max};
        return size;
    }

    public static SizeBounds Size(this ConvexPolygonShape3D concave)
    {
        var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

        foreach (var vertex in concave.Points)
        {
            min = Vector3U.Min(min, vertex);
            max = Vector3U.Max(max, vertex);
        }

        var size = new SizeBounds(){min = min, max = max};
        return size;
    }

    #region Vector3
    public static float Distance(this Vector3 init, Vector3 a1, Vector3 b1)
    {
        IVector3 a = IVector3.GetI(a1);
        IVector3 b = IVector3.GetI(b1);
        float diff_x = a.x - b.x;
        float diff_y = a.y - b.y;
        float diff_z = a.z - b.z;
        return (float)System.Math.Sqrt(diff_x * diff_x + diff_y * diff_y + diff_z * diff_z);
    }
    public static void Normalize(this Vector3 vec3, bool nullparam = false)
    {
        float mag = Vector3U.Magnitude(vec3);
        if (mag > Vector3U.kEpsilon)
            vec3 = vec3 / mag;
        else
            vec3 = Vector3U.zero;
    }

    public static Vector3 GetGlobalRotationDegrees(this Node3D spat)
    {
        var rot = IVector3.GetI(spat.GlobalRotation);
        return new Vector3(UnityMockAnalog.Mathf3.Rad2Deg(rot.x), UnityMockAnalog.Mathf3.Rad2Deg(rot.y), UnityMockAnalog.Mathf3.Rad2Deg(rot.z));
    }

    public static void SetGlobalRotationDegrees(this Node3D spat, Vector3 rotDeegO)
    {
        var rotDeeg = IVector3.GetI(rotDeegO);
        spat.GlobalRotation = new Vector3(UnityMockAnalog.Mathf3.Deg2Rad(rotDeeg.x), UnityMockAnalog.Mathf3.Deg2Rad(rotDeeg.y), UnityMockAnalog.Mathf3.Deg2Rad(rotDeeg.z));
    }
    #endregion
    #region Quat
    public static Vector3 Multiply(this Quaternion rotationO, Vector3 pointO)
        {
            var rotation = IQuat.GetI(rotationO);
            var point = IVector3.GetI(pointO);
            float x = rotation.x * 2F;
            float y = rotation.y * 2F;
            float z = rotation.z * 2F;
            float xx = rotation.x * x;
            float yy = rotation.y * y;
            float zz = rotation.z * z;
            float xy = rotation.x * y;
            float xz = rotation.x * z;
            float yz = rotation.y * z;
            float wx = rotation.w * x;
            float wy = rotation.w * y;
            float wz = rotation.w * z;

            IVector3 res = XVector3.Zero;
            res.x = (1F - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z;
            res.y = (xy + wz) * point.x + (1F - (xx + zz)) * point.y + (yz - wx) * point.z;
            res.z = (xz - wy) * point.x + (yz + wx) * point.y + (1F - (xx + yy)) * point.z;
            return res.Real;
        }
    #endregion
}

public partial struct SizeBounds
{
    public Vector3 min;
    public Vector3 max;
    public Vector3 center => (min + max) * 0.5f;
    public Vector3 size => max - min;
}



public partial struct QuaternionU
{
    // X component of the Quaternion. Don't modify this directly unless you know quaternions inside out.
    public float x;
    // Y component of the Quaternion. Don't modify this directly unless you know quaternions inside out.
    public float y;
    // Z component of the Quaternion. Don't modify this directly unless you know quaternions inside out.
    public float z;
    // W component of the Quaternion. Don't modify this directly unless you know quaternions inside out.
    public float w;

    // Access the x, y, z, w components using [0], [1], [2], [3] respectively.
    public float this[int index]
    {

        get
        {
            switch (index)
            {
                case 0: return x;
                case 1: return y;
                case 2: return z;
                case 3: return w;
                default:
                    throw new System.Exception("Invalid Quaternion index!");
            }
        }


        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                case 2: z = value; break;
                case 3: w = value; break;
                default:
                    throw new System.Exception("Invalid Quaternion index!");
            }
        }
    }

    // Constructs new Quaternion with given x,y,z,w components.

    public QuaternionU(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }

    // Set x, y, z and w components of an existing Quaternion.

    public void Set(float newX, float newY, float newZ, float newW)
    {
        x = newX;
        y = newY;
        z = newZ;
        w = newW;
    }

    static readonly QuaternionU identityQuaternion = new QuaternionU(0F, 0F, 0F, 1F);

    // The identity rotation (RO). This quaternion corresponds to "no rotation": the object
    public static QuaternionU identity
    {

        get
        {
            return identityQuaternion;
        }
    }

    // Combines rotations /lhs/ and /rhs/.

    public static QuaternionU operator *(QuaternionU lhs, QuaternionU rhs)
    {
        return new QuaternionU(
            lhs.w * rhs.x + lhs.x * rhs.w + lhs.y * rhs.z - lhs.z * rhs.y,
            lhs.w * rhs.y + lhs.y * rhs.w + lhs.z * rhs.x - lhs.x * rhs.z,
            lhs.w * rhs.z + lhs.z * rhs.w + lhs.x * rhs.y - lhs.y * rhs.x,
            lhs.w * rhs.w - lhs.x * rhs.x - lhs.y * rhs.y - lhs.z * rhs.z);
    }

    // Rotates the point /point/ with /rotation/.
    public static Vector3 operator *(QuaternionU rotation, Vector3 pointO)
    {
        IVector3 point = XVector3.GetI(pointO);
        float x = rotation.x * 2F;
        float y = rotation.y * 2F;
        float z = rotation.z * 2F;
        float xx = rotation.x * x;
        float yy = rotation.y * y;
        float zz = rotation.z * z;
        float xy = rotation.x * y;
        float xz = rotation.x * z;
        float yz = rotation.y * z;
        float wx = rotation.w * x;
        float wy = rotation.w * y;
        float wz = rotation.w * z;

        IVector3 res = XVector3.Zero;
        res.x = (1F - (yy + zz)) * point.x + (xy - wz) * point.y + (xz + wy) * point.z;
        res.y = (xy + wz) * point.x + (1F - (xx + zz)) * point.y + (yz - wx) * point.z;
        res.z = (xz - wy) * point.x + (yz + wx) * point.y + (1F - (xx + yy)) * point.z;
        return res.Real;
    }

    // *undocumented*
    public const float kEpsilon = 0.000001F;

    // Is the dot product of two quaternions within tolerance for them to be considered equal?

    private static bool IsEqualUsingDot(float dot)
    {
        // Returns false in the presence of NaN values.
        return dot > 1.0f - kEpsilon;
    }

    // Are two quaternions equal to each other?

    public static bool operator ==(QuaternionU lhs, QuaternionU rhs)
    {
        return IsEqualUsingDot(Dot(lhs, rhs));
    }

    // Are two quaternions different from each other?

    public static bool operator !=(QuaternionU lhs, QuaternionU rhs)
    {
        // Returns true in the presence of NaN values.
        return !(lhs == rhs);
    }

    // The dot product between two rotations.

    public static float Dot(QuaternionU a, QuaternionU b)
    {
        return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
    }


    // Returns the angle in degrees between two rotations /a/ and /b/.

    public static float Angle(QuaternionU a, QuaternionU b)
    {
        float dot = Mathf.Min(Mathf.Abs(Dot(a, b)), 1.0F);
        return IsEqualUsingDot(dot) ? 0.0f : UnityMockAnalog.Mathf.Acos(dot) * 2.0F * UnityMockAnalog.Mathf.Rad2Deg;
    }

    // Makes euler angles positive 0/360 with 0.0001 hacked to support old behaviour of QuaternionToEuler
    private static Vector3 Internal_MakePositive(Vector3 euler1)
    {
        float negativeFlip = -0.0001f * UnityMockAnalog.Mathf.Rad2Deg;
        float positiveFlip = 360.0f + negativeFlip;

        IVector3 euler = IVector3.GetI(euler1);

        if (euler.x < negativeFlip)
            euler.x += 360.0f;
        else if (euler.x > positiveFlip)
            euler.x -= 360.0f;

        if (euler.y < negativeFlip)
            euler.y += 360.0f;
        else if (euler.y > positiveFlip)
            euler.y -= 360.0f;

        if (euler.z < negativeFlip)
            euler.z += 360.0f;
        else if (euler.z > positiveFlip)
            euler.z -= 360.0f;

        return euler.Real;
    }


    // public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta)
    // {
    //     float angle = Quaternion.Angle(from, to);
    //     if (angle == 0.0f) return to;
    //     return SlerpUnclamped(from, to, Mathf.Min(1.0f, maxDegreesDelta / angle));
    // }


    public static QuaternionU Normalize(QuaternionU q)
    {
        float mag = Mathf.Sqrt(Dot(q, q));

        if (mag < Mathf.Epsilon)
            return QuaternionU.identity;

        return new QuaternionU(q.x / mag, q.y / mag, q.z / mag, q.w / mag);
    }


    public void Normalize()
    {
        this = Normalize(this);
    }

    public QuaternionU normalized
    {

        get { return Normalize(this); }
    }

    // used to allow Quaternions to be used as keys in hash tables

    public override int GetHashCode()
    {
        return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
    }

    // also required for being able to use Quaternions as keys in hash tables
}



public partial struct Vector3U
{
    // *Undocumented*
    public const float kEpsilon = 0.00001F;
    // *Undocumented*
    public const float kEpsilonNormalSqrt = 1e-15F;

    // X component of the vector.
    public float x;
    // Y component of the vector.
    public float y;
    // Z component of the vector.
    public float z;

    // Linearly interpolates between two vectors.

    public static Vector3 Lerp(Vector3 a1, Vector3 b1, float t)
    {
        IVector3 a = IVector3.GetI(a1);
        IVector3 b = IVector3.GetI(b1);
        t = UnityMockAnalog.Mathf.Clamp01(t);
        return new Vector3(
            a.x + (b.x - a.x) * t,
            a.y + (b.y - a.y) * t,
            a.z + (b.z - a.z) * t
        );
    }

    // Linearly interpolates between two vectors without clamping the interpolant

    public static Vector3 LerpUnclamped(Vector3 a1, Vector3 b1, float t)
    {
        IVector3 a = IVector3.GetI(a1);
        IVector3 b = IVector3.GetI(b1);
        return new Vector3(
            a.x + (b.x - a.x) * t,
            a.y + (b.y - a.y) * t,
            a.z + (b.z - a.z) * t
        );
    }

    // Moves a point /current/ in a straight line towards a /target/ point.

    public static Vector3 MoveTowards(Vector3 current1, Vector3 target1, float maxDistanceDelta)
    {
        IVector3 current = IVector3.GetI(current1);
        IVector3 target = IVector3.GetI(target1);
        // avoid vector ops because current scripting backends are terrible at inlining
        float toVector_x = target.x - current.x;
        float toVector_y = target.y - current.y;
        float toVector_z = target.z - current.z;

        float sqdist = toVector_x * toVector_x + toVector_y * toVector_y + toVector_z * toVector_z;

        if (sqdist == 0 || (maxDistanceDelta >= 0 && sqdist <= maxDistanceDelta * maxDistanceDelta))
            return target.Real;
        var dist = (float)System.Math.Sqrt(sqdist);

        return new Vector3(current.x + toVector_x / dist * maxDistanceDelta,
            current.y + toVector_y / dist * maxDistanceDelta,
            current.z + toVector_z / dist * maxDistanceDelta);
    }



    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed)
    {
        float deltaTime = TimeService.deltaTime;
        return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, deltaTime);
    }



    public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime)
    {
        float deltaTime = TimeService.deltaTime;
        float maxSpeed = UnityMockAnalog.Mathf.Infinity;
        return SmoothDamp(current, target, ref currentVelocity, smoothTime, maxSpeed, deltaTime);
    }

    // Gradually changes a vector towards a desired goal over TimeService.
    public static Vector3 SmoothDamp(Vector3 current1, Vector3 target1, ref Vector3 currentVelocity1, float smoothTime, float maxSpeed, float deltaTime)
    {
        float output_x = 0f;
        float output_y = 0f;
        float output_z = 0f;

        IVector3 current = IVector3.GetI(current1);
        IVector3 target = IVector3.GetI(target1);
        IVector3 currentVelocity = IVector3.GetI(currentVelocity1);

        // Based on Game Programming Gems 4 Chapter 1.10
        smoothTime = UnityMockAnalog.Mathf.Max(0.0001F, smoothTime);
        float omega = 2F / smoothTime;

        float x = omega * deltaTime;
        float exp = 1F / (1F + x + 0.48F * x * x + 0.235F * x * x * x);

        float change_x = current.x - target.x;
        float change_y = current.y - target.y;
        float change_z = current.z - target.z;
        IVector3 originalTo = target;

        // Clamp maximum speed
        float maxChange = maxSpeed * smoothTime;

        float maxChangeSq = maxChange * maxChange;
        float sqrmag = change_x * change_x + change_y * change_y + change_z * change_z;
        if (sqrmag > maxChangeSq)
        {
            var mag = (float)System.Math.Sqrt(sqrmag);
            change_x = change_x / mag * maxChange;
            change_y = change_y / mag * maxChange;
            change_z = change_z / mag * maxChange;
        }

        target.x = current.x - change_x;
        target.y = current.y - change_y;
        target.z = current.z - change_z;

        float temp_x = (currentVelocity.x + omega * change_x) * deltaTime;
        float temp_y = (currentVelocity.y + omega * change_y) * deltaTime;
        float temp_z = (currentVelocity.z + omega * change_z) * deltaTime;

        currentVelocity.x = (currentVelocity.x - omega * temp_x) * exp;
        currentVelocity.y = (currentVelocity.y - omega * temp_y) * exp;
        currentVelocity.z = (currentVelocity.z - omega * temp_z) * exp;

        output_x = target.x + (change_x + temp_x) * exp;
        output_y = target.y + (change_y + temp_y) * exp;
        output_z = target.z + (change_z + temp_z) * exp;

        // Prevent overshooting
        float origMinusCurrent_x = originalTo.x - current.x;
        float origMinusCurrent_y = originalTo.y - current.y;
        float origMinusCurrent_z = originalTo.z - current.z;
        float outMinusOrig_x = output_x - originalTo.x;
        float outMinusOrig_y = output_y - originalTo.y;
        float outMinusOrig_z = output_z - originalTo.z;

        if (origMinusCurrent_x * outMinusOrig_x + origMinusCurrent_y * outMinusOrig_y + origMinusCurrent_z * outMinusOrig_z > 0)
        {
            output_x = originalTo.x;
            output_y = originalTo.y;
            output_z = originalTo.z;

            currentVelocity.x = (output_x - originalTo.x) / deltaTime;
            currentVelocity.y = (output_y - originalTo.y) / deltaTime;
            currentVelocity.z = (output_z - originalTo.z) / deltaTime;
        }

        return new Vector3(output_x, output_y, output_z);
    }

    // Access the x, y, z components using [0], [1], [2] respectively.
    public float this[int index]
    {

        get
        {
            switch (index)
            {
                case 0: return x;
                case 1: return y;
                case 2: return z;
                default:
                    throw new System.Exception("Invalid Vector3 index!");
            }
        }


        set
        {
            switch (index)
            {
                case 0: x = value; break;
                case 1: y = value; break;
                case 2: z = value; break;
                default:
                    throw new System.Exception("Invalid Vector3 index!");
            }
        }
    }

    // Creates a new vector with given x, y, z components.

    //public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
    // Creates a new vector with given x, y components and sets /z/ to zero.

    //public Vector3(float x, float y) { this.x = x; this.y = y; z = 0F; }

    // Set x, y and z components of an existing Vector3.

    public void Set(float newX, float newY, float newZ) { x = newX; y = newY; z = newZ; }

    // Multiplies two vectors component-wise.

    public static Vector3 Scale(Vector3 a1, Vector3 b1) 
    {
        IVector3 a = IVector3.GetI(a1);
        IVector3 b = IVector3.GetI(b1);
        return new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
    }

    // Multiplies every component of this vector by the same component of /scale/.

    public void Scale(Vector3 scale1)
    {
        IVector3 scale = IVector3.GetI(scale1);
        //IVector3 rhs = IVector3.GetI(rhs1);
        x *= scale.x; y *= scale.y; z *= scale.z;
    }

    // Cross Product of two vectors.

    public static Vector3 Cross(Vector3 lhs1, Vector3 rhs1)
    {
        IVector3 lhs = IVector3.GetI(lhs1);
        IVector3 rhs = IVector3.GetI(rhs1);
        return new Vector3(
            lhs.y * rhs.z - lhs.z * rhs.y,
            lhs.z * rhs.x - lhs.x * rhs.z,
            lhs.x * rhs.y - lhs.y * rhs.x);
    }

    // used to allow Vector3s to be used as keys in hash tables

    public override int GetHashCode()
    {
        return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
    }

    // also required for being able to use Vector3s as keys in hash tables

    public override bool Equals(object other)
    {
        if (other is Vector3 v)
            return Equals(v);
        return false;
    }


    public bool Equals(Vector3 other1)
    {
        IVector3 other = IVector3.GetI(other1);
        return x == other.x && y == other.y && z == other.z;
    }

    // Reflects a vector off the plane defined by a normal.

    public static Vector3 Reflect(Vector3 inDirection1, Vector3 inNormal1)
    {
        IVector3 inDirection = IVector3.GetI(inDirection1);
        IVector3 inNormal = IVector3.GetI(inNormal1);
        float factor = -2F * Dot(inNormal.Real, inDirection.Real);
        return new Vector3(factor * inNormal.x + inDirection.x,
            factor * inNormal.y + inDirection.y,
            factor * inNormal.z + inDirection.z);
    }

    // *undoc* --- we have normalized property now

    public static Vector3 Normalize(Vector3 value)
    {
        float mag = Magnitude(value);
        if (mag > kEpsilon)
            return value / mag;
        else
            return zero;
    }

    // Makes this vector have a ::ref::magnitude of 1.



    // Dot Product of two vectors.

    public static float Dot(Vector3 lhs1, Vector3 rhs1)
    {
        IVector3 lhs = IVector3.GetI(lhs1);
        IVector3 rhs = IVector3.GetI(rhs1);
        return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
    }

    // Projects a vector onto another vector.

    public static Vector3 Project(Vector3 vector1, Vector3 onNormal1)
    {
        IVector3 onNormal = IVector3.GetI(onNormal1);
        IVector3 vector = IVector3.GetI(vector1);
        float sqrMag = Dot(onNormal.Real, onNormal.Real);
        if (sqrMag < UnityMockAnalog.Mathf.Epsilon)
            return zero;
        else
        {
            var dot = Dot(vector.Real, onNormal.Real);
            return new Vector3(onNormal.x * dot / sqrMag,
                onNormal.y * dot / sqrMag,
                onNormal.z * dot / sqrMag);
        }
    }

    // Projects a vector onto a plane defined by a normal orthogonal to the plane.

    public static Vector3 ProjectOnPlane(Vector3 vector1, Vector3 planeNormal1)
    {
        IVector3 planeNormal = IVector3.GetI(planeNormal1);
        IVector3 vector = IVector3.GetI(vector1);
        float sqrMag = Dot(planeNormal.Real, planeNormal.Real);
        if (sqrMag < UnityMockAnalog.Mathf.Epsilon)
            return vector.Real;
        else
        {
            var dot = Dot(vector.Real, planeNormal.Real);
            return new Vector3(vector.x - planeNormal.x * dot / sqrMag,
                vector.y - planeNormal.y * dot / sqrMag,
                vector.z - planeNormal.z * dot / sqrMag);
        }
    }

    // Returns the angle in degrees between /from/ and /to/. This is always the smallest

    public static float Angle(Vector3 from, Vector3 to)
    {
        // sqrt(a) * sqrt(b) = sqrt(a * b) -- valid for real numbers
        float denominator = (float)Mathf.Sqrt(Vector3U.SqrMagnitude(from) * Vector3U.SqrMagnitude(to));
        if (denominator < kEpsilonNormalSqrt)
            return 0F;

        float dot = UnityMockAnalog.Mathf.Clamp(Dot(from, to) / denominator, -1F, 1F);
        return ((float)Mathf.Acos(dot)) * UnityMockAnalog.Mathf.Rad2Deg;
    }

    // The smaller of the two possible angles between the two vectors is returned, therefore the result will never be greater than 180 degrees or smaller than -180 degrees.
    // If you imagine the from and to vectors as lines on a piece of paper, both originating from the same point, then the /axis/ vector would point up out of the paper.
    // The measured angle between the two vectors would be positive in a clockwise direction and negative in an anti-clockwise direction.

    public static float SignedAngle(Vector3 from1, Vector3 to1, Vector3 axis1)
    {
        IVector3 from = IVector3.GetI(from1);
        IVector3 to = IVector3.GetI(to1);
        IVector3 axis = IVector3.GetI(axis1);

        float unsignedAngle = Angle(from.Real, to.Real);
        
        float cross_x = from.y * to.z - from.z * to.y;
        float cross_y = from.z * to.x - from.x * to.z;
        float cross_z = from.x * to.y - from.y * to.x;
        float sign = UnityMockAnalog.Mathf.Sign(axis.x * cross_x + axis.y * cross_y + axis.z * cross_z);
        return unsignedAngle * sign;
    }

    // Returns the distance between /a/ and /b/.

    public static float Distance(Vector3 a1, Vector3 b1)
    {
        IVector3 a = IVector3.GetI(a1);
        IVector3 b = IVector3.GetI(b1);
        float diff_x = a.x - b.x;
        float diff_y = a.y - b.y;
        float diff_z = a.z - b.z;
        return (float)Mathf.Sqrt(diff_x * diff_x + diff_y * diff_y + diff_z * diff_z);
    }

    // Returns a copy of /vector/ with its magnitude clamped to /maxLength/.

    public static Vector3 ClampMagnitude(Vector3 vector1, float maxLength)
    {
        float sqrmag = Vector3U.SqrMagnitude(vector1);
        IVector3 vector = IVector3.GetI(vector1);
        if (sqrmag > maxLength * maxLength)
        {
            float mag = (float)Mathf.Sqrt(sqrmag);
            //these intermediate variables force the intermediate result to be
            //of float precision. without this, the intermediate result can be of higher
            //precision, which changes behavior.
            float normalized_x = vector.x / mag;
            float normalized_y = vector.y / mag;
            float normalized_z = vector.z / mag;
            return new Vector3(normalized_x * maxLength,
                normalized_y * maxLength,
                normalized_z * maxLength);
        }
        return vector.Real;
    }

    // *undoc* --- there's a property now

    public static float Magnitude(Vector3 vector1)
    {
        IVector3 vector = IVector3.GetI(vector1);
        return (float)Mathf.Sqrt(vector.x * vector.x + vector.y * vector.y + vector.z * vector.z);
    }

    // Returns the length of this vector (RO).
    public float magnitude
    {

        get { return (float)Mathf.Sqrt(x * x + y * y + z * z); }
    }

    // *undoc* --- there's a property now

    public static float SqrMagnitude(Vector3 vector1)
    {
        IVector3 vector = IVector3.GetI(vector1);
        return vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
    }

    // Returns the squared length of this vector (RO).
    public float sqrMagnitude { get { return x * x + y * y + z * z; } }

    // Returns a vector that is made from the smallest components of two vectors.

    public static Vector3 Min(Vector3 lhs1, Vector3 rhs1)
    {
        IVector3 lhs = IVector3.GetI(lhs1);
        IVector3 rhs = IVector3.GetI(rhs1);
        return new Vector3(Mathf.Min(lhs.x, rhs.x), UnityMockAnalog.Mathf.Min(lhs.y, rhs.y), UnityMockAnalog.Mathf.Min(lhs.z, rhs.z));
    }

    // Returns a vector that is made from the largest components of two vectors.

    public static Vector3 Max(Vector3 lhs1, Vector3 rhs1)
    {
        IVector3 lhs = IVector3.GetI(lhs1);
        IVector3 rhs = IVector3.GetI(rhs1);
        return new Vector3(Mathf.Max(lhs.x, rhs.x), UnityMockAnalog.Mathf.Max(lhs.y, rhs.y), UnityMockAnalog.Mathf.Max(lhs.z, rhs.z));
    }

    static readonly Vector3 zeroVector = new Vector3(0F, 0F, 0F);
    static readonly Vector3 oneVector = new Vector3(1F, 1F, 1F);
    static readonly Vector3 upVector = new Vector3(0F, 1F, 0F);
    static readonly Vector3 downVector = new Vector3(0F, -1F, 0F);
    static readonly Vector3 leftVector = new Vector3(-1F, 0F, 0F);
    static readonly Vector3 rightVector = new Vector3(1F, 0F, 0F);
    static readonly Vector3 forwardVector = new Vector3(0F, 0F, 1F);
    static readonly Vector3 backVector = new Vector3(0F, 0F, -1F);
    static readonly Vector3 positiveInfinityVector = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
    static readonly Vector3 negativeInfinityVector = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

    // Shorthand for writing @@Vector3(0, 0, 0)@@
    public static Vector3 zero { get { return zeroVector; } }
    // Shorthand for writing @@Vector3(1, 1, 1)@@
    public static Vector3 one { get { return oneVector; } }
    // Shorthand for writing @@Vector3(0, 0, 1)@@
    public static Vector3 forward { get { return forwardVector; } }
    public static Vector3 back { get { return backVector; } }
    // Shorthand for writing @@Vector3(0, 1, 0)@@
    public static Vector3 up { get { return upVector; } }
    public static Vector3 down { get { return downVector; } }
    public static Vector3 left { get { return leftVector; } }
    // Shorthand for writing @@Vector3(1, 0, 0)@@
    public static Vector3 right { get { return rightVector; } }
    // Shorthand for writing @@Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity)@@
    public static Vector3 positiveInfinity { get { return positiveInfinityVector; } }
    // Shorthand for writing @@Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity)@@
    public static Vector3 negativeInfinity { get { return negativeInfinityVector; } }


    [System.Obsolete("Use Vector3.forward instead.")]
    public static Vector3 fwd { get { return new Vector3(0F, 0F, 1F); } }
    [System.Obsolete("Use Vector3.Angle instead. AngleBetween uses radians instead of degrees and was deprecated for this reason")]
    public static float AngleBetween(Vector3 from, Vector3 to) { return (float)Mathf.Acos(Mathf.Clamp(Vector3U.Dot(Vector3U.Normalize(from), Vector3U.Normalize(to)), -1F, 1F)); }
    [System.Obsolete("Use Vector3.ProjectOnPlane instead.")]
    public static Vector3 Exclude(Vector3 excludeThis, Vector3 fromThat) { return ProjectOnPlane(fromThat, excludeThis); }
}