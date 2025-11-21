using System;
using Godot; // Требуется для доступа к платформенным типам Godot

namespace CrossGodot
{
    public static class Godot3To4Extensions
    {
        public static Godot.Vector3 Xform(this Godot.Basis basis, Vector3 vector)
        {
            return basis * (vector);
        }
    }
    /// <summary>
    /// Кросс-платформенный интерфейс-адаптер для Godot.Vector2.
    /// </summary>
    public interface IVector2 : IEquatable<IVector2>
    {
        // Свойство для доступа к реальному инстансу.
        // Это позволяет default-методам интерфейса модифицировать структуру.
#if GODOT4_0_OR_GREATER
        Godot.Vector2 Real { get; set; }
#else
        Godot.Vector2 Real { get; set; }
#endif

        /// <summary>
        /// Кросс-платформенный X компонент.
        /// </summary>
        float x
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.X;
#else
                return Real.x;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.X = value;
#else
                v.x = value;
#endif
                Real = v; // Присваиваем измененную копию обратно
            }
        }

        /// <summary>
        /// Кросс-платформенный Y компонент.
        /// </summary>
        float y
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.Y;
#else
                return Real.y;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.Y = value;
#else
                v.y = value;
#endif
                Real = v;
            }
        }

        /// <summary>
        /// Индексатор
        /// </summary>
        float this[int index]
        {
            get => Real[index];
            set
            {
                var v = Real;
                v[index] = value;
                Real = v;
            }
        }

        public static IVector2 GetI(Godot.Vector2 vector) => new XVector2(vector);
        public static IVector2 GetI(float x, float y) => new XVector2(x, y);

        // --- Методы с возвратом IVector2 ---

        IVector2 Abs() => new XVector2(Real.Abs());
        IVector2 Bounce(IVector2 normal) => new XVector2(Real.Bounce(normal.Real));
        IVector2 Ceil() => new XVector2(Real.Ceil());
        [Obsolete("Clamped is deprecated because it has been renamed to LimitLength.")]
        //IVector2 Clamped(float length) => new XVector2(Real.Clamped(length));
        IVector2 CubicInterpolate(IVector2 b, IVector2 preA, IVector2 postB, float weight)
            => new XVector2(Real.CubicInterpolate(b.Real, preA.Real, postB.Real, weight));
        IVector2 DirectionTo(IVector2 b) => new XVector2(Real.DirectionTo(b.Real));
        IVector2 Floor() => new XVector2(Real.Floor());
        IVector2 Inverse() => new XVector2(Real.Inverse());
        //IVector2 LinearInterpolate(IVector2 to, float weight) => new XVector2(Real.LinearInterpolate(to.Real, weight));
        //IVector2 LinearInterpolate(IVector2 to, IVector2 weight) => new XVector2(Real.LinearInterpolate(to.Real, weight.Real));
        IVector2 LimitLength(float length = 1f) => new XVector2(Real.LimitLength(length));
        IVector2 MoveToward(IVector2 to, float delta) => new XVector2(Real.MoveToward(to.Real, delta));
        IVector2 Normalized() => new XVector2(Real.Normalized());
        //IVector2 Perpendicular() => new XVector2(Real.Perpendicular());
        IVector2 PosMod(float mod) => new XVector2(Real.PosMod(mod));
        IVector2 PosMod(IVector2 modv) => new XVector2(Real.PosMod(modv.Real));
        IVector2 Project(IVector2 onNormal) => new XVector2(Real.Project(onNormal.Real));
        IVector2 Reflect(IVector2 normal) => new XVector2(Real.Reflect(normal.Real));
        IVector2 Rotated(float angle) => new XVector2(Real.Rotated(angle));
        IVector2 Round() => new XVector2(Real.Round());
        IVector2 Sign() => new XVector2(Real.Sign());
        IVector2 Slerp(IVector2 to, float weight) => new XVector2(Real.Slerp(to.Real, weight));
        IVector2 Slide(IVector2 normal) => new XVector2(Real.Slide(normal.Real));
        IVector2 Snapped(IVector2 step) => new XVector2(Real.Snapped(step.Real));
        //IVector2 Tangent() => new XVector2(Real.Tangent());

        // --- Методы с другими возвращаемыми типами ---

        float Angle() => Real.Angle();
        float AngleTo(IVector2 to) => Real.AngleTo(to.Real);
        float AngleToPoint(IVector2 to) => Real.AngleToPoint(to.Real);
        float Aspect() => Real.Aspect();
        float Cross(IVector2 b) => Real.Cross(b.Real);
        float DistanceSquaredTo(IVector2 to) => Real.DistanceSquaredTo(to.Real);
        float DistanceTo(IVector2 to) => Real.DistanceTo(to.Real);
        float Dot(IVector2 with) => Real.Dot(with.Real);
        bool IsNormalized() => Real.IsNormalized();
        float Length() => Real.Length();
        float LengthSquared() => Real.LengthSquared();
        //Vector2.Axis MaxAxis() => Real.MaxAxis();
        //Vector2.Axis MinAxis() => Real.MinAxis();
        bool IsEqualApprox(IVector2 other) => Real.IsEqualApprox(other.Real);

        // --- Реализация IEquatable ---
        bool IEquatable<IVector2>.Equals(IVector2 other)
        {
            if (other == null) return false;
            return Real.Equals(other.Real);
        }
    }

    /// <summary>
    /// Кросс-платформенная структура-адаптер для Godot.Vector2.
    /// Реализует IVector2 и предоставляет статическое API и операторы.
    /// </summary>
    public struct XVector2 : IVector2, IEquatable<XVector2>
    {
        // --- Реализация интерфейса ---

#if GODOT4_0_OR_GREATER
        public Godot.Vector2 Real { get; set; }
#else
        public Godot.Vector2 Real { get; set; }
#endif

        /// <summary>
        /// Получает реальный (платформенный) инстанс Godot.Vector2.
        /// </summary>
        public Godot.Vector2 GetReal() => Real;

        // --- Конструкторы ---

        public XVector2(float x, float y)
        {
#if GODOT4_0_OR_GREATER
            Real = new Godot.Vector2(x, y);
#else
            Real = new Godot.Vector2(x, y);
#endif
        }

#if GODOT4_0_OR_GREATER
        public XVector2(Godot.Vector2 v) { Real = v; }
#else
        public XVector2(Godot.Vector2 v) { Real = v; }
#endif


        public static IVector2 GetI(Godot.Vector2 vector) => new XVector2(vector);
        public static IVector2 GetI(float x, float y) => new XVector2(x, y);

        // --- Статические свойства (возвращают интерфейс) ---

        public static IVector2 Zero => new XVector2(Godot.Vector2.Zero);
        [Obsolete("Use a negative sign with Vector2.One instead.")]
        //public static IVector2 NegOne => new XVector2(Godot.Vector2.NegOne);
        public static IVector2 One => new XVector2(Godot.Vector2.One);
        public static IVector2 Inf => new XVector2(Godot.Vector2.Inf);
        public static IVector2 Up => new XVector2(Godot.Vector2.Up);
        public static IVector2 Down => new XVector2(Godot.Vector2.Down);
        public static IVector2 Right => new XVector2(Godot.Vector2.Right);
        public static IVector2 Left => new XVector2(Godot.Vector2.Left);

        // --- Операторы (работают с XVector2) ---

        public static XVector2 operator +(XVector2 left, XVector2 right) => new XVector2(left.Real + right.Real);
        public static XVector2 operator -(XVector2 left, XVector2 right) => new XVector2(left.Real - right.Real);
        public static XVector2 operator -(XVector2 vec) => new XVector2(-vec.Real);
        public static XVector2 operator *(XVector2 vec, float scale) => new XVector2(vec.Real * scale);
        public static XVector2 operator *(float scale, XVector2 vec) => new XVector2(scale * vec.Real);
        public static XVector2 operator *(XVector2 left, XVector2 right) => new XVector2(left.Real * right.Real);
        public static XVector2 operator /(XVector2 vec, float divisor) => new XVector2(vec.Real / divisor);
        public static XVector2 operator /(XVector2 vec, XVector2 divisorv) => new XVector2(vec.Real / divisorv.Real);
        public static XVector2 operator %(XVector2 vec, float divisor) => new XVector2(vec.Real % divisor);
        public static XVector2 operator %(XVector2 vec, XVector2 divisorv) => new XVector2(vec.Real % divisorv.Real);

        public static bool operator ==(XVector2 left, XVector2 right) => left.Real == right.Real;
        public static bool operator !=(XVector2 left, XVector2 right) => left.Real != right.Real;
        public static bool operator <(XVector2 left, XVector2 right) => left.Real < right.Real;
        public static bool operator >(XVector2 left, XVector2 right) => left.Real > right.Real;
        public static bool operator <=(XVector2 left, XVector2 right) => left.Real <= right.Real;
        public static bool operator >=(XVector2 left, XVector2 right) => left.Real >= right.Real;

        // --- Стандартные переопределения ---

        public override bool Equals(object obj) => obj is XVector2 other && Equals(other);
        public bool Equals(XVector2 other) => Real.Equals(other.Real);
        public override int GetHashCode() => Real.GetHashCode();
        public override string ToString() => Real.ToString();
        public string ToString(string format) => Real.ToString(format);
    }


    /// <summary>
    /// Кросс-платформенный интерфейс-адаптер для Godot.Vector3.
    /// </summary>
    public interface IVector3 : IEquatable<IVector3>
    {
        // Свойство для доступа к реальному инстансу
#if GODOT4_0_OR_GREATER
        Godot.Vector3 Real { get; set; }
#else
        Godot.Vector3 Real { get; set; }
#endif

        // --- Кросс-платформенные компоненты ---
        float x
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.X;
#else
                return Real.x;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.X = value;
#else
                v.x = value;
#endif
                Real = v;
            }
        }

        float y
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.Y;
#else
                return Real.y;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.Y = value;
#else
                v.y = value;
#endif
                Real = v;
            }
        }

        float z
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.Z;
#else
                return Real.z;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.Z = value;
#else
                v.z = value;
#endif
                Real = v;
            }
        }

        /// <summary>
        /// Индексатор
        /// </summary>
        float this[int index]
        {
            get => Real[index];
            set
            {
                var v = Real;
                v[index] = value;
                Real = v;
            }
        }

        // --- Методы с возвратом IVector3 ---

        public static IVector3 GetI(Godot.Vector3 vector) => new XVector3(vector);
        public static IVector3 GetI(float x, float y, float z) => new XVector3(x, y, z);

        IVector3 Abs() => new XVector3(Real.Abs());
        IVector3 Bounce(IVector3 normal) => new XVector3(Real.Bounce(normal.Real));
        IVector3 Ceil() => new XVector3(Real.Ceil());
        IVector3 Cross(IVector3 b) => new XVector3(Real.Cross(b.Real));
        IVector3 CubicInterpolate(IVector3 b, IVector3 preA, IVector3 postB, float weight)
            => new XVector3(Real.CubicInterpolate(b.Real, preA.Real, postB.Real, weight));
        IVector3 DirectionTo(IVector3 b) => new XVector3(Real.DirectionTo(b.Real));
        IVector3 Floor() => new XVector3(Real.Floor());
        IVector3 Inverse() => new XVector3(Real.Inverse());
        //IVector3 LinearInterpolate(IVector3 to, float weight) => new XVector3(Real.LinearInterpolate(to.Real, weight));
        //IVector3 LinearInterpolate(IVector3 to, IVector3 weight) => new XVector3(Real.LinearInterpolate(to.Real, weight.Real));
        IVector3 LimitLength(float length = 1f) => new XVector3(Real.LimitLength(length));
        IVector3 MoveToward(IVector3 to, float delta) => new XVector3(Real.MoveToward(to.Real, delta));
        IVector3 Normalized() => new XVector3(Real.Normalized());
        IVector3 PosMod(float mod) => new XVector3(Real.PosMod(mod));
        IVector3 PosMod(IVector3 modv) => new XVector3(Real.PosMod(modv.Real));
        IVector3 Project(IVector3 onNormal) => new XVector3(Real.Project(onNormal.Real));
        IVector3 Reflect(IVector3 normal) => new XVector3(Real.Reflect(normal.Real));
        IVector3 Round() => new XVector3(Real.Round());
        IVector3 Sign() => new XVector3(Real.Sign());
        IVector3 Slerp(IVector3 to, float weight) => new XVector3(Real.Slerp(to.Real, weight));
        IVector3 Slide(IVector3 normal) => new XVector3(Real.Slide(normal.Real));
        IVector3 Snapped(IVector3 step) => new XVector3(Real.Snapped(step.Real));

        // Вращение требует Basis, который мы здесь не адаптируем,
        // но предполагаем, что его API (конструктор, Xform) не изменилось.
        IVector3 Rotated(IVector3 axis, float angle)
        {
#if GODOT4_0_OR_GREATER
            var realBasis = new Godot.Basis(axis.Real, angle);
            return new XVector3(realBasis.Xform(this.Real));
#else
            var realBasis = new Godot.Basis(axis.Real, angle);
            return new XVector3(realBasis.Xform(this.Real));
#endif
        }

        // --- Методы с другими возвращаемыми типами ---

        float AngleTo(IVector3 to) => Real.AngleTo(to.Real);
        float DistanceSquaredTo(IVector3 b) => Real.DistanceSquaredTo(b.Real);
        float DistanceTo(IVector3 b) => Real.DistanceTo(b.Real);
        float Dot(IVector3 b) => Real.Dot(b.Real);
        bool IsNormalized() => Real.IsNormalized();
        float Length() => Real.Length();
        float LengthSquared() => Real.LengthSquared();
        // Vector3.Axis MaxAxis() => Real.MaxAxis();
        // Vector3.Axis MinAxis() => Real.MinAxis();
        Basis Outer(IVector3 b) => Real.Outer(b.Real); // Возвращаем платформенный Basis
        float SignedAngleTo(IVector3 to, IVector3 axis) => Real.SignedAngleTo(to.Real, axis.Real);
        //Basis ToDiagonalMatrix() => Real.ToDiagonalMatrix(); // Возвращаем платформенный Basis
        bool IsEqualApprox(IVector3 other) => Real.IsEqualApprox(other.Real);

        // --- Реализация IEquatable ---
        bool IEquatable<IVector3>.Equals(IVector3 other)
        {
            if (other == null) return false;
            return Real.Equals(other.Real);
        }
    }

    /// <summary>
    /// Кросс-платформенная структура-адаптер для Godot.Vector3.
    /// Реализует IVector3 и предоставляет статическое API и операторы.
    /// </summary>
    public struct XVector3 : IVector3, IEquatable<XVector3>
    {
        // --- Реализация интерфейса ---

#if GODOT4_0_OR_GREATER
        public Godot.Vector3 Real { get; set; }
#else
        public Godot.Vector3 Real { get; set; }
#endif

        /// <summary>
        /// Получает реальный (платформенный) инстанс Godot.Vector3.
        /// </summary>
        public Godot.Vector3 GetReal() => Real;

        // --- Конструкторы ---

        public XVector3(float x, float y, float z)
        {
#if GODOT4_0_OR_GREATER
            Real = new Godot.Vector3(x, y, z);
#else
            Real = new Godot.Vector3(x, y, z);
#endif
        }

#if GODOT4_0_OR_GREATER
        public XVector3(Godot.Vector3 v) { Real = v; }
#else
        public XVector3(Godot.Vector3 v) { Real = v; }
#endif

        // --- Статические свойства (возвращают интерфейс) ---

        public static IVector3 GetI(Godot.Vector3 vector) => new XVector3(vector);

        public static IVector3 Zero => new XVector3(Godot.Vector3.Zero);
        public static IVector3 One => new XVector3(Godot.Vector3.One);
        [Obsolete("Use a negative sign with Vector3.One instead.")]
        //public static IVector3 NegOne => new XVector3(Godot.Vector3.NegOne);
        public static IVector3 Inf => new XVector3(Godot.Vector3.Inf);
        public static IVector3 Up => new XVector3(Godot.Vector3.Up);
        public static IVector3 Down => new XVector3(Godot.Vector3.Down);
        public static IVector3 Right => new XVector3(Godot.Vector3.Right);
        public static IVector3 Left => new XVector3(Godot.Vector3.Left);
        public static IVector3 Forward => new XVector3(Godot.Vector3.Forward);
        public static IVector3 Back => new XVector3(Godot.Vector3.Back);

        // --- Операторы (работают с XVector3) ---

        public static XVector3 operator +(XVector3 left, XVector3 right) => new XVector3(left.Real + right.Real);
        public static XVector3 operator -(XVector3 left, XVector3 right) => new XVector3(left.Real - right.Real);
        public static XVector3 operator -(XVector3 vec) => new XVector3(-vec.Real);
        public static XVector3 operator *(XVector3 vec, float scale) => new XVector3(vec.Real * scale);
        public static XVector3 operator *(float scale, XVector3 vec) => new XVector3(scale * vec.Real);
        public static XVector3 operator *(XVector3 left, XVector3 right) => new XVector3(left.Real * right.Real);
        public static XVector3 operator /(XVector3 vec, float divisor) => new XVector3(vec.Real / divisor);
        public static XVector3 operator /(XVector3 vec, XVector3 divisorv) => new XVector3(vec.Real / divisorv.Real);
        public static XVector3 operator %(XVector3 vec, float divisor) => new XVector3(vec.Real % divisor);
        public static XVector3 operator %(XVector3 vec, XVector3 divisorv) => new XVector3(vec.Real % divisorv.Real);

        public static bool operator ==(XVector3 left, XVector3 right) => left.Real == right.Real;
        public static bool operator !=(XVector3 left, XVector3 right) => left.Real != right.Real;
        public static bool operator <(XVector3 left, XVector3 right) => left.Real < right.Real;
        public static bool operator >(XVector3 left, XVector3 right) => left.Real > right.Real;
        public static bool operator <=(XVector3 left, XVector3 right) => left.Real <= right.Real;
        public static bool operator >=(XVector3 left, XVector3 right) => left.Real >= right.Real;

        // --- Стандартные переопределения ---

        public override bool Equals(object obj) => obj is XVector3 other && Equals(other);
        public bool Equals(XVector3 other) => Real.Equals(other.Real);
        public override int GetHashCode() => Real.GetHashCode();
        public override string ToString() => Real.ToString();
        public string ToString(string format) => Real.ToString(format);
    }

    /// <summary>
    /// Кросс-платформенный интерфейс-адаптер для Godot.Quat.
    /// </summary>
    public interface IQuat : IEquatable<IQuat>
    {
        // Свойство для доступа к реальному инстансу
#if GODOT4_0_OR_GREATER
        Godot.Quaternion Real { get; set; } // В Godot 4 Quat -> Quaternion
#else
        Godot.Quat Real { get; set; }
#endif

        // --- Кросс-платформенные компоненты ---
        float x
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.X;
#else
                return Real.x;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.X = value;
#else
                v.x = value;
#endif
                Real = v;
            }
        }

        float y
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.Y;
#else
                return Real.y;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.Y = value;
#else
                v.y = value;
#endif
                Real = v;
            }
        }

        float z
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.Z;
#else
                return Real.z;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.Z = value;
#else
                v.z = value;
#endif
                Real = v;
            }
        }

        float w
        {
            get
            {
#if GODOT4_0_OR_GREATER
                return Real.W;
#else
                return Real.w;
#endif
            }
            set
            {
                var v = Real;
#if GODOT4_0_OR_GREATER
                v.W = value;
#else
                v.w = value;
#endif
                Real = v;
            }
        }

        /// <summary>
        /// Индексатор
        /// </summary>
        float this[int index]
        {
            get => Real[index];
            set
            {
                var v = Real;
                v[index] = value;
                Real = v;
            }
        }

        public static IQuat GetI(Godot.Quaternion vector) => new XQuat(vector);

        // --- Свойства ---

        float Length => Real.Length();
        float LengthSquared => Real.LengthSquared();

        // --- Методы ---

        float AngleTo(IQuat to) => Real.AngleTo(to.Real);
        // IQuat CubicSlerp(IQuat b, IQuat preA, IQuat postB, float weight)
        //     => new XQuat(Real.CubicSlerp(b.Real, preA.Real, postB.Real, weight));
        float Dot(IQuat b) => Real.Dot(b.Real);
        IQuat Inverse() => new XQuat(Real.Inverse());
        bool IsNormalized() => Real.IsNormalized();
        IQuat Normalized() => new XQuat(Real.Normalized());
        IQuat Slerp(IQuat to, float weight) => new XQuat(Real.Slerp(to.Real, weight));
        IQuat Slerpni(IQuat to, float weight) => new XQuat(Real.Slerpni(to.Real, weight));

        // Методы, зависящие от других типов
        IVector3 GetEuler()
        {
#if GODOT4_0_OR_GREATER
            return new XVector3(Real.GetEuler());
#else
            // В Godot 3 GetEuler() использует Basis
            if (!Real.IsNormalized())
            {
                throw new InvalidOperationException("Quat is not normalized");
            }
            return new XVector3(new Godot.Basis(Real).GetEuler());
#endif
        }

        IVector3 Xform(IVector3 v)
        {
#if GODOT4_0_OR_GREATER
            return new XVector3(Real * v.Real); // Godot 4 имеет operator * (Quaternion, Vector3)
#else
            return new XVector3(Real.Xform(v.Real));
#endif
        }

        bool IsEqualApprox(IQuat other) => Real.IsEqualApprox(other.Real);

        // --- Устаревшие методы ---
        [Obsolete("Set is deprecated. Use the Quat(real_t, real_t, real_t, real_t) constructor instead.", true)]
        void Set(float x, float y, float z, float w) => Real = new XQuat(x, y, z, w).Real;
        [Obsolete("Set is deprecated. Use the Quat(Quat) constructor instead.", true)]
        void Set(IQuat q) => Real = q.Real;
        [Obsolete("SetAxisAngle is deprecated. Use the Quat(Vector3, real_t) constructor instead.", true)]
        void SetAxisAngle(IVector3 axis, float angle) => Real = new XQuat(axis, angle).Real;
        [Obsolete("SetEuler is deprecated. Use the Quat(Vector3) constructor instead.", true)]
        void SetEuler(IVector3 eulerYXZ) => Real = new XQuat(eulerYXZ).Real;

        // --- Реализация IEquatable ---
        bool IEquatable<IQuat>.Equals(IQuat other)
        {
            if (other == null) return false;
            return Real.Equals(other.Real);
        }
    }

    /// <summary>
    /// Кросс-платформенная структура-адаптер для Godot.Quat/Quaternion.
    /// Реализует IQuat и предоставляет статическое API и операторы.
    /// </summary>
    public struct XQuat : IQuat, IEquatable<XQuat>
    {
        // --- Реализация интерфейса ---

        #if GODOT4_0_OR_GREATER
        public Godot.Quaternion Real { get; set; }
        public Godot.Quaternion GetReal() => Real;
        #else
        public Godot.Quat Real { get; set; }
        public Godot.Quat GetReal() => Real;
        #endif

        // --- Конструкторы ---

        public XQuat(float x, float y, float z, float w)
        {
            #if GODOT4_0_OR_GREATER
            Real = new Godot.Quaternion(x, y, z, w);
            #else
            Real = new Godot.Quat(x, y, z, w);
            #endif
        }

        #if GODOT4_0_OR_GREATER
        public XQuat(Godot.Quaternion q) { Real = q; }
        public XQuat(Godot.Basis basis) { Real = new Godot.Quaternion(basis); }
        public XQuat(IVector3 eulerYXZ) { Real = Godot.Quaternion.FromEuler(eulerYXZ.Real); }
        public XQuat(IVector3 axis, float angle) { Real = new Godot.Quaternion(axis.Real, angle); }
        #else
        public XQuat(Godot.Quat q) { Real = q; }
        public XQuat(Godot.Basis basis) { Real = new Godot.Quat(basis); }
        public XQuat(IVector3 eulerYXZ) { Real = new Godot.Quat(eulerYXZ.Real); }
        public XQuat(IVector3 axis, float angle) { Real = new Godot.Quat(axis.Real, angle); }
        #endif
        
        public XQuat(IQuat q) { Real = q.Real; }


        // --- Статические свойства (возвращают интерфейс) ---
        public static IQuat GetI(Godot.Quaternion vector) => new XQuat(vector);
        public static IQuat GetI(float x, float y, float z, float w) => new XQuat(x, y, z, w);
        public static IQuat Identity => new XQuat(
            #if GODOT4_0_OR_GREATER
            Godot.Quaternion.Identity
            #else
            Godot.Quat.Identity
            #endif
        );

        // --- Операторы (работают с XQuat) ---

        public static XQuat operator *(XQuat left, XQuat right) => new XQuat(left.Real * right.Real);
        public static XQuat operator +(XQuat left, XQuat right) => new XQuat(left.Real + right.Real);
        public static XQuat operator -(XQuat left, XQuat right) => new XQuat(left.Real - right.Real);
        public static XQuat operator -(XQuat quat) => new XQuat(-quat.Real);
        public static XQuat operator *(XQuat left, float right) => new XQuat(left.Real * right);
        public static XQuat operator *(float left, XQuat right) => new XQuat(left * right.Real);
        public static XQuat operator /(XQuat left, float right) => new XQuat(left.Real / right);

        // Оператор Xform в Godot 4 заменен на *
        public static XVector3 operator *(XQuat left, XVector3 right)
        {
            #if GODOT4_0_OR_GREATER
            return new XVector3(left.Real * right.Real);
            #else
            return new XVector3(left.Real.Xform(right.Real));
            #endif
        }


        public static bool operator ==(XQuat left, XQuat right) => left.Real == right.Real;
        public static bool operator !=(XQuat left, XQuat right) => left.Real != right.Real;
        
        // --- Устаревшие операторы (из Godot 3) ---
        //[Obsolete("This operator does not have the correct behavior and will be replaced in the future. Do not use this.")]
        // public static XQuat operator *(XQuat left, XVector3 right)
        // {
        //     #if GODOT4_0_OR_GREATER
        //     // В Godot 4 этого оператора нет. Эмулируем (хотя он и deprecated).
        //     // Эта логика из Godot 3, но с типами Godot 4
        //     return new XQuat(new Godot.Quaternion(
        //          left.Real.W * right.Real.X + left.Real.Y * right.Real.Z - left.Real.Z * right.Real.Y,
        //          left.Real.W * right.Real.Y + left.Real.Z * right.Real.X - left.Real.X * right.Real.Z,
        //          left.Real.W * right.Real.Z + left.Real.X * right.Real.Y - left.Real.Y * right.Real.X,
        //         -left.Real.X * right.Real.X - left.Real.Y * right.Real.Y - left.Real.Z * right.Real.Z
        //     ));
        //     #else
        //     return new XQuat(left.Real * right.Real);
        //     #endif
        // }
        
        //[Obsolete("This operator does not have the correct behavior and will be replaced in the future. Do not use this.")]
        // public static XQuat operator *(XVector3 left, XQuat right)
        // {
        //     #if GODOT4_0_OR_GREATER
        //     // В Godot 4 этого оператора нет. Эмулируем.
        //     return new XQuat(new Godot.Quaternion(
        //         right.Real.W * left.Real.X + right.Real.Y * left.Real.Z - right.Real.Z * left.Real.Y,
        //         right.Real.W * left.Real.Y + right.Real.Z * left.Real.X - right.Real.X * left.Real.Z,
        //         right.Real.W * left.Real.Z + right.Real.X * left.Real.Y - right.Real.Y * left.Real.X,
        //        -right.Real.X * left.Real.X - right.Real.Y * left.Real.Y - right.Real.Z * left.Real.Z
        //    ));
        //     #else
        //     return new XQuat(left.Real * right.Real);
        //     #endif
        // }


        // --- Стандартные переопределения ---

        public override bool Equals(object obj) => obj is XQuat other && Equals(other);
        public bool Equals(XQuat other) => Real.Equals(other.Real);
        public override int GetHashCode() => Real.GetHashCode();
        public override string ToString() => Real.ToString();
        public string ToString(string format) => Real.ToString(format);
    }
}