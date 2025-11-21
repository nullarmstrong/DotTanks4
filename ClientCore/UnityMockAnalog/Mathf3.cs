using System;
using Godot;

namespace UnityMockAnalog
{
    public static class Mathf3
    {
        //
        // Summary:
        //     The circle constant, the circumference of the unit circle in radians.
        public const float Tau = (float)Math.PI * 2f;

        //
        // Summary:
        //     Constant that represents how many times the diameter of a circle fits around
        //     its perimeter. This is equivalent to Mathf.Tau / 2.
        public const float Pi = (float)Math.PI;

        //
        // Summary:
        //     Positive infinity. For negative infinity, use -Mathf.Inf.
        public const float Inf = float.PositiveInfinity;

        //
        // Summary:
        //     "Not a Number", an invalid value. NaN has special properties, including that
        //     it is not equal to itself. It is output by some invalid operations, such as dividing
        //     zero by zero.
        public const float NaN = float.NaN;

        private const float _deg2RadConst = (float)Math.PI / 180f;

        private const float _rad2DegConst = 57.29578f;

        //
        // Summary:
        //     The natural number e.
        public const float E = (float)Math.E;

        //
        // Summary:
        //     The square root of 2.
        public const float Sqrt2 = 1.4142135f;

        //
        // Summary:
        //     A very small number used for float comparison with error tolerance. 1e-06 with
        //     single-precision floats, but 1e-14 if REAL_T_IS_DOUBLE.
        public const float Epsilon = 1E-06f;

        //
        // Summary:
        //     Returns the absolute value of s (i.e. positive value).
        //
        // Parameters:
        //   s:
        //     The input number.
        //
        // Returns:
        //     The absolute value of s.
        public static int Abs(int s)
        {
            return Math.Abs(s);
        }

        //
        // Summary:
        //     Returns the absolute value of s (i.e. positive value).
        //
        // Parameters:
        //   s:
        //     The input number.
        //
        // Returns:
        //     The absolute value of s.
        public static float Abs(float s)
        {
            return Math.Abs(s);
        }

        //
        // Summary:
        //     Returns the arc cosine of s in radians. Use to get the angle of cosine s.
        //
        // Parameters:
        //   s:
        //     The input cosine value. Must be on the range of -1.0 to 1.0.
        //
        // Returns:
        //     An angle that would result in the given cosine value. On the range 0 to Tau/2.
        public static float Acos(float s)
        {
            return (float)Math.Acos(s);
        }

        //
        // Summary:
        //     Returns the arc sine of s in radians. Use to get the angle of sine s.
        //
        // Parameters:
        //   s:
        //     The input sine value. Must be on the range of -1.0 to 1.0.
        //
        // Returns:
        //     An angle that would result in the given sine value. On the range -Tau/4 to Tau/4.
        public static float Asin(float s)
        {
            return (float)Math.Asin(s);
        }

        //
        // Summary:
        //     Returns the arc tangent of s in radians. Use to get the angle of tangent s. The
        //     method cannot know in which quadrant the angle should fall. See Godot.Mathf.Atan2(System.Single,System.Single)
        //     if you have both y and x.
        //
        // Parameters:
        //   s:
        //     The input tangent value.
        //
        // Returns:
        //     An angle that would result in the given tangent value. On the range -Tau/4 to
        //     Tau/4.
        public static float Atan(float s)
        {
            return (float)Math.Atan(s);
        }

        //
        // Summary:
        //     Returns the arc tangent of y and x in radians. Use to get the angle of the tangent
        //     of y/x. To compute the value, the method takes into account the sign of both
        //     arguments in order to determine the quadrant. Important note: The Y coordinate
        //     comes first, by convention.
        //
        // Parameters:
        //   y:
        //     The Y coordinate of the point to find the angle to.
        //
        //   x:
        //     The X coordinate of the point to find the angle to.
        //
        // Returns:
        //     An angle that would result in the given tangent value. On the range -Tau/2 to
        //     Tau/2.
        public static float Atan2(float y, float x)
        {
            return (float)Math.Atan2(y, x);
        }

        //
        // Summary:
        //     Converts a 2D point expressed in the cartesian coordinate system (X and Y axis)
        //     to the polar coordinate system (a distance from the origin and an angle).
        //
        // Parameters:
        //   x:
        //     The input X coordinate.
        //
        //   y:
        //     The input Y coordinate.
        //
        // Returns:
        //     A Godot.Vector2 with X representing the distance and Y representing the angle.
        public static Vector2 Cartesian2Polar(float x, float y)
        {
            return new Vector2(Sqrt(x * x + y * y), Atan2(y, x));
        }

        //
        // Summary:
        //     Rounds s upward (towards positive infinity).
        //
        // Parameters:
        //   s:
        //     The number to ceil.
        //
        // Returns:
        //     The smallest whole number that is not less than s.
        public static float Ceil(float s)
        {
            return (float)Math.Ceiling(s);
        }

        //
        // Summary:
        //     Clamps a value so that it is not less than min and not more than max.
        //
        // Parameters:
        //   value:
        //     The value to clamp.
        //
        //   min:
        //     The minimum allowed value.
        //
        //   max:
        //     The maximum allowed value.
        //
        // Returns:
        //     The clamped value.
        public static int Clamp(int value, int min, int max)
        {
            return (value < min) ? min : ((value > max) ? max : value);
        }

        //
        // Summary:
        //     Clamps a value so that it is not less than min and not more than max.
        //
        // Parameters:
        //   value:
        //     The value to clamp.
        //
        //   min:
        //     The minimum allowed value.
        //
        //   max:
        //     The maximum allowed value.
        //
        // Returns:
        //     The clamped value.
        public static float Clamp(float value, float min, float max)
        {
            return (value < min) ? min : ((value > max) ? max : value);
        }

        //
        // Summary:
        //     Returns the cosine of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The cosine of that angle.
        public static float Cos(float s)
        {
            return (float)Math.Cos(s);
        }

        //
        // Summary:
        //     Returns the hyperbolic cosine of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The hyperbolic cosine of that angle.
        public static float Cosh(float s)
        {
            return (float)Math.Cosh(s);
        }

        //
        // Summary:
        //     Converts an angle expressed in degrees to radians.
        //
        // Parameters:
        //   deg:
        //     An angle expressed in degrees.
        //
        // Returns:
        //     The same angle expressed in radians.
        public static float Deg2Rad(float deg)
        {
            return deg * ((float)Math.PI / 180f);
        }

        //
        // Summary:
        //     Easing function, based on exponent. The curve values are: 0 is constant, 1 is
        //     linear, 0 to 1 is ease-in, 1 or more is ease-out. Negative values are in-out/out-in.
        //
        //
        // Parameters:
        //   s:
        //     The value to ease.
        //
        //   curve:
        //     0 is constant, 1 is linear, 0 to 1 is ease-in, 1 or more is ease-out.
        //
        // Returns:
        //     The eased value.
        public static float Ease(float s, float curve)
        {
            if (s < 0f)
            {
                s = 0f;
            }
            else if (s > 1f)
            {
                s = 1f;
            }

            if (curve > 0f)
            {
                if (curve < 1f)
                {
                    return 1f - Pow(1f - s, 1f / curve);
                }

                return Pow(s, curve);
            }

            if (curve < 0f)
            {
                if (s < 0.5f)
                {
                    return Pow(s * 2f, 0f - curve) * 0.5f;
                }

                return (1f - Pow(1f - (s - 0.5f) * 2f, 0f - curve)) * 0.5f + 0.5f;
            }

            return 0f;
        }

        //
        // Summary:
        //     The natural exponential function. It raises the mathematical constant e to the
        //     power of s and returns it.
        //
        // Parameters:
        //   s:
        //     The exponent to raise e to.
        //
        // Returns:
        //     e raised to the power of s.
        public static float Exp(float s)
        {
            return (float)Math.Exp(s);
        }

        //
        // Summary:
        //     Rounds s downward (towards negative infinity).
        //
        // Parameters:
        //   s:
        //     The number to floor.
        //
        // Returns:
        //     The largest whole number that is not more than s.
        public static float Floor(float s)
        {
            return (float)Math.Floor(s);
        }

        //
        // Summary:
        //     Returns a normalized value considering the given range. This is the opposite
        //     of Godot.Mathf.Lerp(System.Single,System.Single,System.Single).
        //
        // Parameters:
        //   from:
        //     The start value for interpolation.
        //
        //   to:
        //     The destination value for interpolation.
        //
        //   weight:
        //     The interpolated value.
        //
        // Returns:
        //     The resulting value of the inverse interpolation. The returned value will be
        //     between 0.0 and 1.0 if weight is between from and to (inclusive).
        public static float InverseLerp(float from, float to, float weight)
        {
            return (weight - from) / (to - from);
        }

        //
        // Summary:
        //     Returns true if a and b are approximately equal to each other. The comparison
        //     is done using a tolerance calculation with Godot.Mathf.Epsilon.
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        // Returns:
        //     A bool for whether or not the two values are approximately equal.
        public static bool IsEqualApprox(float a, float b)
        {
            if (a == b)
            {
                return true;
            }

            float num = 1E-06f * Abs(a);
            if (num < 1E-06f)
            {
                num = 1E-06f;
            }

            return Abs(a - b) < num;
        }

        //
        // Summary:
        //     Returns whether s is an infinity value (either positive infinity or negative
        //     infinity).
        //
        // Parameters:
        //   s:
        //     The value to check.
        //
        // Returns:
        //     A bool for whether or not the value is an infinity value.
        public static bool IsInf(float s)
        {
            return float.IsInfinity(s);
        }

        //
        // Summary:
        //     Returns whether s is a NaN ("Not a Number" or invalid) value.
        //
        // Parameters:
        //   s:
        //     The value to check.
        //
        // Returns:
        //     A bool for whether or not the value is a NaN value.
        public static bool IsNaN(float s)
        {
            return float.IsNaN(s);
        }

        //
        // Summary:
        //     Returns true if s is approximately zero. The comparison is done using a tolerance
        //     calculation with Godot.Mathf.Epsilon. This method is faster than using Godot.Mathf.IsEqualApprox(System.Single,System.Single)
        //     with one value as zero.
        //
        // Parameters:
        //   s:
        //     The value to check.
        //
        // Returns:
        //     A bool for whether or not the value is nearly zero.
        public static bool IsZeroApprox(float s)
        {
            return Abs(s) < 1E-06f;
        }

        //
        // Summary:
        //     Linearly interpolates between two values by a normalized value. This is the opposite
        //     Godot.Mathf.InverseLerp(System.Single,System.Single,System.Single).
        //
        // Parameters:
        //   from:
        //     The start value for interpolation.
        //
        //   to:
        //     The destination value for interpolation.
        //
        //   weight:
        //     A value on the range of 0.0 to 1.0, representing the amount of interpolation.
        //
        //
        // Returns:
        //     The resulting value of the interpolation.
        public static float Lerp(float from, float to, float weight)
        {
            return from + (to - from) * weight;
        }

        //
        // Summary:
        //     Linearly interpolates between two angles (in radians) by a normalized value.
        //     Similar to Godot.Mathf.Lerp(System.Single,System.Single,System.Single), but interpolates
        //     correctly when the angles wrap around Godot.Mathf.Tau.
        //
        // Parameters:
        //   from:
        //     The start angle for interpolation.
        //
        //   to:
        //     The destination angle for interpolation.
        //
        //   weight:
        //     A value on the range of 0.0 to 1.0, representing the amount of interpolation.
        //
        //
        // Returns:
        //     The resulting angle of the interpolation.
        public static float LerpAngle(float from, float to, float weight)
        {
            float num = (to - from) % ((float)Math.PI * 2f);
            float num2 = 2f * num % ((float)Math.PI * 2f) - num;
            return from + num2 * weight;
        }

        //
        // Summary:
        //     Natural logarithm. The amount of time needed to reach a certain level of continuous
        //     growth. Note: This is not the same as the "log" function on most calculators,
        //     which uses a base 10 logarithm.
        //
        // Parameters:
        //   s:
        //     The input value.
        //
        // Returns:
        //     The natural log of s.
        public static float Log(float s)
        {
            return (float)Math.Log(s);
        }

        //
        // Summary:
        //     Returns the maximum of two values.
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        // Returns:
        //     Whichever of the two values is higher.
        public static int Max(int a, int b)
        {
            return (a > b) ? a : b;
        }

        //
        // Summary:
        //     Returns the maximum of two values.
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        // Returns:
        //     Whichever of the two values is higher.
        public static float Max(float a, float b)
        {
            return (a > b) ? a : b;
        }

        //
        // Summary:
        //     Returns the minimum of two values.
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        // Returns:
        //     Whichever of the two values is lower.
        public static int Min(int a, int b)
        {
            return (a < b) ? a : b;
        }

        //
        // Summary:
        //     Returns the minimum of two values.
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        // Returns:
        //     Whichever of the two values is lower.
        public static float Min(float a, float b)
        {
            return (a < b) ? a : b;
        }

        //
        // Summary:
        //     Moves from toward to by the delta value. Use a negative delta value to move away.
        //
        //
        // Parameters:
        //   from:
        //     The start value.
        //
        //   to:
        //     The value to move towards.
        //
        //   delta:
        //     The amount to move by.
        //
        // Returns:
        //     The value after moving.
        public static float MoveToward(float from, float to, float delta)
        {
            if (Abs(to - from) <= delta)
            {
                return to;
            }

            return from + (float)Sign(to - from) * delta;
        }

        //
        // Summary:
        //     Returns the nearest larger power of 2 for the integer value.
        //
        // Parameters:
        //   value:
        //     The input value.
        //
        // Returns:
        //     The nearest larger power of 2.
        public static int NearestPo2(int value)
        {
            value--;
            value |= value >> 1;
            value |= value >> 2;
            value |= value >> 4;
            value |= value >> 8;
            value |= value >> 16;
            value++;
            return value;
        }

        //
        // Summary:
        //     Converts a 2D point expressed in the polar coordinate system (a distance from
        //     the origin r and an angle th) to the cartesian coordinate system (X and Y axis).
        //
        //
        // Parameters:
        //   r:
        //     The distance from the origin.
        //
        //   th:
        //     The angle of the point.
        //
        // Returns:
        //     A Godot.Vector2 representing the cartesian coordinate.
        public static Vector2 Polar2Cartesian(float r, float th)
        {
            return new Vector2(r * Cos(th), r * Sin(th));
        }

        //
        // Summary:
        //     Performs a canonical Modulus operation, where the output is on the range [0,
        //     b).
        //
        // Parameters:
        //   a:
        //     The dividend, the primary input.
        //
        //   b:
        //     The divisor. The output is on the range [0, b).
        //
        // Returns:
        //     The resulting output.
        public static int PosMod(int a, int b)
        {
            int num = a % b;
            if ((num < 0 && b > 0) || (num > 0 && b < 0))
            {
                num += b;
            }

            return num;
        }

        //
        // Summary:
        //     Performs a canonical Modulus operation, where the output is on the range [0,
        //     b).
        //
        // Parameters:
        //   a:
        //     The dividend, the primary input.
        //
        //   b:
        //     The divisor. The output is on the range [0, b).
        //
        // Returns:
        //     The resulting output.
        public static float PosMod(float a, float b)
        {
            float num = a % b;
            if ((num < 0f && b > 0f) || (num > 0f && b < 0f))
            {
                num += b;
            }

            return num;
        }

        //
        // Summary:
        //     Returns the result of x raised to the power of y.
        //
        // Parameters:
        //   x:
        //     The base.
        //
        //   y:
        //     The exponent.
        //
        // Returns:
        //     x raised to the power of y.
        public static float Pow(float x, float y)
        {
            return (float)Math.Pow(x, y);
        }

        //
        // Summary:
        //     Converts an angle expressed in radians to degrees.
        //
        // Parameters:
        //   rad:
        //     An angle expressed in radians.
        //
        // Returns:
        //     The same angle expressed in degrees.
        public static float Rad2Deg(float rad)
        {
            return rad * 57.29578f;
        }

        //
        // Summary:
        //     Maps a value from [inFrom, inTo] to [outFrom, outTo].
        //
        // Parameters:
        //   value:
        //     The value to map.
        //
        //   inFrom:
        //     The start value for the input interpolation.
        //
        //   inTo:
        //     The destination value for the input interpolation.
        //
        //   outFrom:
        //     The start value for the output interpolation.
        //
        //   outTo:
        //     The destination value for the output interpolation.
        //
        // Returns:
        //     The resulting mapped value mapped.
        public static float RangeLerp(float value, float inFrom, float inTo, float outFrom, float outTo)
        {
            return Lerp(outFrom, outTo, InverseLerp(inFrom, inTo, value));
        }

        //
        // Summary:
        //     Rounds s to the nearest whole number, with halfway cases rounded towards the
        //     nearest multiple of two.
        //
        // Parameters:
        //   s:
        //     The number to round.
        //
        // Returns:
        //     The rounded number.
        public static float Round(float s)
        {
            return (float)Math.Round(s);
        }

        //
        // Summary:
        //     Returns the sign of s: -1 or 1. Returns 0 if s is 0.
        //
        // Parameters:
        //   s:
        //     The input number.
        //
        // Returns:
        //     One of three possible values: 1, -1, or 0.
        public static int Sign(int s)
        {
            if (s == 0)
            {
                return 0;
            }

            return (s >= 0) ? 1 : (-1);
        }

        //
        // Summary:
        //     Returns the sign of s: -1 or 1. Returns 0 if s is 0.
        //
        // Parameters:
        //   s:
        //     The input number.
        //
        // Returns:
        //     One of three possible values: 1, -1, or 0.
        public static int Sign(float s)
        {
            if (s == 0f)
            {
                return 0;
            }

            return (!(s < 0f)) ? 1 : (-1);
        }

        //
        // Summary:
        //     Returns the sine of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The sine of that angle.
        public static float Sin(float s)
        {
            return (float)Math.Sin(s);
        }

        //
        // Summary:
        //     Returns the hyperbolic sine of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The hyperbolic sine of that angle.
        public static float Sinh(float s)
        {
            return (float)Math.Sinh(s);
        }

        //
        // Summary:
        //     Returns a number smoothly interpolated between from and to, based on the weight.
        //     Similar to Godot.Mathf.Lerp(System.Single,System.Single,System.Single), but interpolates
        //     faster at the beginning and slower at the end.
        //
        // Parameters:
        //   from:
        //     The start value for interpolation.
        //
        //   to:
        //     The destination value for interpolation.
        //
        //   weight:
        //     A value representing the amount of interpolation.
        //
        // Returns:
        //     The resulting value of the interpolation.
        public static float SmoothStep(float from, float to, float weight)
        {
            if (IsEqualApprox(from, to))
            {
                return from;
            }

            float num = Clamp((weight - from) / (to - from), 0f, 1f);
            return num * num * (3f - 2f * num);
        }

        //
        // Summary:
        //     Returns the square root of s, where s is a non-negative number. If you need negative
        //     inputs, use System.Numerics.Complex.
        //
        // Parameters:
        //   s:
        //     The input number. Must not be negative.
        //
        // Returns:
        //     The square root of s.
        public static float Sqrt(float s)
        {
            return (float)Math.Sqrt(s);
        }

        //
        // Summary:
        //     Returns the position of the first non-zero digit, after the decimal point. Note
        //     that the maximum return value is 10, which is a design decision in the implementation.
        //
        //
        // Parameters:
        //   step:
        //     The input value.
        //
        // Returns:
        //     The position of the first non-zero digit.
        public static int StepDecimals(float step)
        {
            double[] array = new double[9] { 0.9999, 0.09999, 0.009999, 0.0009999, 9.999E-05, 9.999E-06, 9.999E-07, 9.999E-08, 9.999E-09 };
            double num = Abs(step);
            double num2 = num - (double)(int)num;
            for (int i = 0; i < array.Length; i++)
            {
                if (num2 >= array[i])
                {
                    return i;
                }
            }

            return 0;
        }

        //
        // Summary:
        //     Snaps float value s to a given step. This can also be used to round a floating
        //     point number to an arbitrary number of decimals.
        //
        // Parameters:
        //   s:
        //     The value to stepify.
        //
        //   step:
        //     The step size to snap to.
        //
        // Returns:
        //     The snapped value.
        public static float Stepify(float s, float step)
        {
            if (step != 0f)
            {
                return Floor(s / step + 0.5f) * step;
            }

            return s;
        }

        //
        // Summary:
        //     Returns the tangent of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The tangent of that angle.
        public static float Tan(float s)
        {
            return (float)Math.Tan(s);
        }

        //
        // Summary:
        //     Returns the hyperbolic tangent of angle s in radians.
        //
        // Parameters:
        //   s:
        //     The angle in radians.
        //
        // Returns:
        //     The hyperbolic tangent of that angle.
        public static float Tanh(float s)
        {
            return (float)Math.Tanh(s);
        }

        //
        // Summary:
        //     Wraps value between min and max. Usable for creating loop-alike behavior or infinite
        //     surfaces. If min is 0, this is equivalent to Godot.Mathf.PosMod(System.Int32,System.Int32),
        //     so prefer using that instead.
        //
        // Parameters:
        //   value:
        //     The value to wrap.
        //
        //   min:
        //     The minimum allowed value and lower bound of the range.
        //
        //   max:
        //     The maximum allowed value and upper bound of the range.
        //
        // Returns:
        //     The wrapped value.
        public static int Wrap(int value, int min, int max)
        {
            int num = max - min;
            if (num == 0)
            {
                return min;
            }

            return min + ((value - min) % num + num) % num;
        }

        //
        // Summary:
        //     Wraps value between min and max. Usable for creating loop-alike behavior or infinite
        //     surfaces. If min is 0, this is equivalent to Godot.Mathf.PosMod(System.Single,System.Single),
        //     so prefer using that instead.
        //
        // Parameters:
        //   value:
        //     The value to wrap.
        //
        //   min:
        //     The minimum allowed value and lower bound of the range.
        //
        //   max:
        //     The maximum allowed value and upper bound of the range.
        //
        // Returns:
        //     The wrapped value.
        public static float Wrap(float value, float min, float max)
        {
            float num = max - min;
            if (IsZeroApprox(num))
            {
                return min;
            }

            return min + ((value - min) % num + num) % num;
        }

        //
        // Summary:
        //     Returns the amount of digits after the decimal place.
        //
        // Parameters:
        //   s:
        //     The input value.
        //
        // Returns:
        //     The amount of digits.
        public static int DecimalCount(float s)
        {
            return DecimalCount((decimal)s);
        }

        //
        // Summary:
        //     Returns the amount of digits after the decimal place.
        //
        // Parameters:
        //   s:
        //     The input decimal value.
        //
        // Returns:
        //     The amount of digits.
        public static int DecimalCount(decimal s)
        {
            return BitConverter.GetBytes(decimal.GetBits(s)[3])[2];
        }

        //
        // Summary:
        //     Rounds s upward (towards positive infinity). This is the same as Godot.Mathf.Ceil(System.Single),
        //     but returns an int.
        //
        // Parameters:
        //   s:
        //     The number to ceil.
        //
        // Returns:
        //     The smallest whole number that is not less than s.
        public static int CeilToInt(float s)
        {
            return (int)Math.Ceiling(s);
        }

        //
        // Summary:
        //     Rounds s downward (towards negative infinity). This is the same as Godot.Mathf.Floor(System.Single),
        //     but returns an int.
        //
        // Parameters:
        //   s:
        //     The number to floor.
        //
        // Returns:
        //     The largest whole number that is not more than s.
        public static int FloorToInt(float s)
        {
            return (int)Math.Floor(s);
        }

        //
        // Summary:
        //     Rounds s to the nearest whole number. This is the same as Godot.Mathf.Round(System.Single),
        //     but returns an int.
        //
        // Parameters:
        //   s:
        //     The number to round.
        //
        // Returns:
        //     The rounded number.
        public static int RoundToInt(float s)
        {
            return (int)Math.Round(s);
        }

        //
        // Summary:
        //     Returns true if a and b are approximately equal to each other. The comparison
        //     is done using the provided tolerance value. If you want the tolerance to be calculated
        //     for you, use Godot.Mathf.IsEqualApprox(System.Single,System.Single).
        //
        // Parameters:
        //   a:
        //     One of the values.
        //
        //   b:
        //     The other value.
        //
        //   tolerance:
        //     The pre-calculated tolerance value.
        //
        // Returns:
        //     A bool for whether or not the two values are equal.
        public static bool IsEqualApprox(float a, float b, float tolerance)
        {
            if (a == b)
            {
                return true;
            }

            return Abs(a - b) < tolerance;
        }
    }
}
