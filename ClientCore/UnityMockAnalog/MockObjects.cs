using System;
using System.Threading;
using System.Runtime.CompilerServices;
using Godot;
using System.Globalization;
using System.Collections.Generic;
using UnityMockAnalog.Physics;

namespace UnityMockAnalog.Raycast
{

    public struct RaycastHit
    {
        public CollisionObject3D collider;
        public int colliderInstanceID;

        public Vector3 point;
        public Vector3 normal;
        public float distance;

        public Node3D transform
        {
            get
            {
                RigidBody3D body = rigidbody;
                if (body != null)
                    return body as Node3D;
                else if (collider != null)
                    return collider as Node3D;
                else
                    return null;
            }
        }

        public RigidBody3D rigidbody { get { return collider != null ? collider.GetParentOrNull<RigidBody3D>() : null; } }
    }

    public enum QueryTriggerInteraction
    {
        UseGlobal = 0,
        Ignore = 1,
        Collide = 2
    }

    public partial struct Ray : IFormattable
    {
        private Vector3 m_Origin;
        private Vector3 m_Direction;

        // Creates a ray starting at /origin/ along /direction/.
        public Ray(Vector3 origin, Vector3 direction)
        {
            m_Origin = origin;
            m_Direction = direction.Normalized();
        }

        // The origin point of the ray.
        public Vector3 origin
        {
            get { return m_Origin; }
            set { m_Origin = value; }
        }

        // The direction of the ray.
        public Vector3 direction
        {
            get { return m_Direction; }
            set { m_Direction = value.Normalized(); }
        }

        // Returns a point at /distance/ units along the ray.
        public Vector3 GetPoint(float distance)
        {
            return m_Origin + m_Direction * distance;
        }

        public override string ToString()
        {
            return ToString(null, null);
        }

        public string ToString(string format)
        {
            return ToString(format, null);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (string.IsNullOrEmpty(format))
                format = "F2";
            if (formatProvider == null)
                formatProvider = CultureInfo.InvariantCulture.NumberFormat;
            return ($"Origin: {m_Origin.ToString()}, Dir: {m_Direction.ToString()}");
        }
    }

    public class LayerMaskStorage
    {
        static private Dictionary<string, int> layersSIStorage;
        static private Dictionary<int, string> layersISStorage;
        static public Dictionary<string, int> LayersS
        {
            get
            {
                if (layersSIStorage == null)
                {
                    InitLayers();
                }
                return layersSIStorage;
            }
        }
        static public Dictionary<int, string> LayersI
        {
            get
            {
                if (layersISStorage == null)
                {
                    InitLayers();
                }
                return layersISStorage;
            }
        }
        private static void InitLayers()
        {
            layersISStorage = new Dictionary<int, string>();
            layersSIStorage = new Dictionary<string, int>();

            // Итерация по всем 32 возможным слоям
            for (int i = 1; i < 33; i++)
            {
                // Формирование пути к настройке слоя
                string settingPath = $"layer_names/3d_physics/layer_{i}";

                // Получение имени слоя
                var layerName = ProjectSettings.GetSetting(settingPath).AsString() as string;

                if (!string.IsNullOrEmpty(layerName))
                {
                    // Добавление слоя в оба словаря
                    layersISStorage.Add(i, layerName);
                    layersSIStorage.Add(layerName, i);
                }
            }

            // Отладочный вывод
            if (layersISStorage.Count == 0)
            {
                GD.PrintErr("Failed to load any 3D physics layers.");
            }
            else
            {
                GD.Print($"Loaded {layersISStorage.Count} 3D physics layers.");
            }
        }
    }

    public struct LayerMask
    {
        private int m_Mask;

        public static implicit operator int(LayerMask mask)
        {
            return mask.m_Mask;
        }

        // implicitly converts an integer to a LayerMask
        public static implicit operator LayerMask(int intVal)
        {
            LayerMask mask;
            mask.m_Mask = intVal;
            return mask;
        }

        // Converts a layer mask value to an integer value.
        public int value
        {
            get { return m_Mask; }
            set { m_Mask = value; }
        }

        public static string LayerToName(int layer)
        {
            return LayerMaskStorage.LayersI[layer];
        }

        public static int NameToLayer(string layerName)
        {
            return LayerMaskStorage.LayersS[layerName];
        }

        public static int GetMask(params string[] layerNames)
        {
            if (layerNames == null) throw new ArgumentNullException("layerNames");

            int mask = 0;
            foreach (string name in layerNames)
            {
                int layer = NameToLayer(name);

                if (layer != -1)
                {
                    //mask |= 1 << layer;
                    mask += Convert.ToInt32(Mathf.Pow(2, layer-1));
                }
            }
            return mask;
        }
    }

    public partial class Physics
    {
        //Matches kFloatMaxMinusEpsilon in PhysicsConstants.h; currently used in e.g., EnforceJointLimitsConsistency()
        internal const float k_MaxFloatMinusEpsilon = 340282326356119260000000000000000000000f;

        public const int IgnoreRaycastLayer = 1 << 2;
        public const int DefaultRaycastLayers = ~IgnoreRaycastLayer;
        public const int AllLayers = ~0;

        // extern private unsafe static void GetIntegrationInfos(out IntPtr integrations, out ulong integrationCount);

        // internal static ReadOnlySpan<IntegrationInfo> GetIntegrationInfos()
        // {
        //     unsafe
        //     {
        //         IntPtr integrations;
        //         ulong count;
        //         GetIntegrationInfos(out integrations, out count);

        //         return new ReadOnlySpan<IntegrationInfo>(integrations.ToPointer(), (int)count);
        //     }
        // }

        // extern internal static uint GetCurrentIntegrationId();

        private static Vector3? cached_gravity = null;
        public static Vector3 gravity { get
        {
            if (cached_gravity == null)
            {
                cached_gravity = ((Vector3)ProjectSettings.GetSetting("physics/3d/default_gravity_vector")) * ((float)ProjectSettings.GetSetting("physics/3d/default_gravity"));
            }
            return (Vector3)cached_gravity;
        } }

        private static bool stayShowRaycast = true;
        private static bool stayAlwaysRaycast = true;
        extern public static float defaultContactOffset { get; set; }
        extern public static float sleepThreshold { get; set; }
        extern public static bool queriesHitTriggers { get; set; }
        extern public static bool queriesHitBackfaces { get; set; }
        extern public static float bounceThreshold { get; set; }
        extern public static float defaultMaxDepenetrationVelocity { get; set; }
        extern public static int defaultSolverIterations { get; set; }
        extern public static int defaultSolverVelocityIterations { get; set; }
        //extern public static SimulationMode simulationMode { get; set; }

        extern static public float defaultMaxAngularSpeed { get; set; }
        extern static public bool improvedPatchFriction { get; set; }

        extern static public bool invokeCollisionCallbacks { get; set; }

        private static Godot.RayCast3D rayCastNodeStorage = null;

        private static Godot.RayCast3D rayCastNodeCached
        {
            get
            {
                if (rayCastNodeStorage == null)
                {
                    rayCastNodeStorage = new RayCast3D();
                    GodotRootStorage.globalRoot.AddChild(rayCastNodeStorage);
                    rayCastNodeStorage.DebugShapeThickness = 1;
                }
                return rayCastNodeStorage;
            }
        }

        // [NativeProperty("DefaultPhysicsSceneHandle", true, TargetType.Function, true)]
        // extern public static PhysicsScene defaultPhysicsScene { get; }

        // extern public static void IgnoreCollision([NotNull] Collider collider1, [NotNull] Collider collider2, [DefaultValue("true")] bool ignore);

        // 
        // public static void IgnoreCollision(Collider collider1, Collider collider2)
        // {
        //     IgnoreCollision(collider1, collider2, true);
        // }

        // [NativeName("IgnoreCollision")]
        // extern public static void IgnoreLayerCollision(int layer1, int layer2, [DefaultValue("true")] bool ignore);

        // 
        // public static void IgnoreLayerCollision(int layer1, int layer2)
        // {
        //     IgnoreLayerCollision(layer1, layer2, true);
        // }

        // extern public static bool GetIgnoreLayerCollision(int layer1, int layer2);

        // extern public static bool GetIgnoreCollision([NotNull] Collider collider1, [NotNull] Collider collider2);
        // static public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.Raycast(origin, direction, maxDistance, layerMask, queryTriggerInteraction);
        // }




		public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, uint layerMask, QueryTriggerInteraction queryTriggerInteraction, RayCast3D rayCastNode = null)
        {
            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Устанавливаем параметры RayCast
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
            rayCastNode.TargetPosition = direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = layerMask;
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

            // Выполняем проверку на пересечение
            if (rayCastNode.IsColliding())
            {
                var collider = rayCastNode.GetCollider();

                if (queryTriggerInteraction == QueryTriggerInteraction.Collide)
                {
                    // Включаем триггеры без дополнительной фильтрации
                    rayCastNode.Enabled = stayShowRaycast;
                    return true;
                }
                else
                {
                    // Исключаем триггеры (проверяем, не является ли объект StaticBody/Area)
                    if (collider is StaticBody3D || collider is RigidBody3D )
                    {
                        rayCastNode.Enabled = stayShowRaycast;
                        return true;
                    }
                }
            }
            rayCastNode.Enabled = stayShowRaycast;
            return false;
        }


        // static public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
        // {
        //     return defaultPhysicsScene.Raycast(origin, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, uint layerMask, RayCast3D rayCastNode = null)
        {
            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Устанавливаем параметры RayCast
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
            rayCastNode.TargetPosition = direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = layerMask;
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

            var resultCollide = rayCastNode.IsColliding();
            rayCastNode.Enabled = stayShowRaycast;
            return resultCollide;
        }


        // static public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.Raycast(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        // }

        public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, uint layerMask, QueryTriggerInteraction queryTriggerInteraction, RayCast3D rayCastNode = null)
        {
            hitInfo = default; // Инициализируем пустую структуру RaycastHit

            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Настраиваем RayCast ноду
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, ray.origin);
            rayCastNode.TargetPosition = ray.direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = layerMask;
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

            if (rayCastNode.IsColliding())
            {
                var collider = rayCastNode.GetCollider();

                // Проверяем, нужно ли учитывать триггеры
                if (queryTriggerInteraction == QueryTriggerInteraction.Ignore && collider is Area3D)
                {
                    rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                    return false;
                }

                // Заполняем информацию о попадании
                hitInfo = new RaycastHit
                {
                    point = rayCastNode.GetCollisionPoint(),
                    normal = rayCastNode.GetCollisionNormal(),
                    distance = ray.origin.DistanceTo(rayCastNode.GetCollisionPoint()),
                    collider = collider as CollisionObject3D
                };

                rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                return true;
            }

            rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
            return false;
        }


        static public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, RayCast3D rayCastNode = null)
        {
            return Raycast(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal, rayCastNode);
        }

        static public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction, bool unitymode = false, ProxyRigidbody proxyRigidbody = null, RayCast3D rayCastNode = null)
        {
            if(unitymode && proxyRigidbody != null)
            {
                return Raycast(proxyRigidbody.TranslateVector(ray.origin), proxyRigidbody.TranslateVector(ray.direction), out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal, rayCastNode);
            }
            else
                return Raycast(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal, rayCastNode);
        }

        public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, RayCast3D rayCastNode = null)
        {
            // Проверяем входные параметры
            if (results == null || results.Length == 0)
                return 0;

            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            int hitCount = 0;

            // Настраиваем RayCast ноду
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
            rayCastNode.TargetPosition = direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = Convert.ToUInt32(layerMask);
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            for (int i = 0; i < results.Length; i++)
            {
                rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

                if (rayCastNode.IsColliding())
                {
                    // Заполняем структуру RaycastHit
                    results[hitCount] = new RaycastHit
                    {
                        point = rayCastNode.GetCollisionPoint(),
                        normal = rayCastNode.GetCollisionNormal(),
                        distance = origin.DistanceTo(rayCastNode.GetCollisionPoint()),
                        collider = rayCastNode.GetCollider() as CollisionObject3D
                    };

                    hitCount++;

                    // Изменяем начальную точку для следующего луча, чтобы пропустить текущий коллайдер
                    origin = rayCastNode.GetCollisionPoint() + direction.Normalized() * 0.01f;
                    rayCastNode.Enabled = false; // Отключаем перед настройкой
                    rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
                }
                else
                {
                    break;
                }
            }

            rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast в конце
            return hitCount;
        }

        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction, RayCast3D rayCastNode = null)
        {
            hitInfo = default; // Инициализируем структуру RaycastHit

            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Настраиваем RayCast ноду
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
            rayCastNode.TargetPosition = direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = Convert.ToUInt32(layerMask);
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки
            
            if (rayCastNode.IsColliding())
            {
                var collider = rayCastNode.GetCollider();

                // Проверяем, нужно ли учитывать триггеры
                if (queryTriggerInteraction == QueryTriggerInteraction.Ignore && collider is Area3D)
                {
                    rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                    return false;
                }

                // Заполняем информацию о попадании
                hitInfo = new RaycastHit
                {
                    point = rayCastNode.GetCollisionPoint(),
                    normal = rayCastNode.GetCollisionNormal(),
                    distance = origin.DistanceTo(rayCastNode.GetCollisionPoint()),
                    collider = collider as CollisionObject3D
                };

                rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                return true;
            }

            rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
            return false; // Ничего не найдено
        }


        public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, RayCast3D rayCastNode = null)
        {
            hitInfo = default; // Инициализируем пустую структуру RaycastHit

            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Настраиваем RayCast ноду
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, origin);
            rayCastNode.TargetPosition = direction.Normalized() * maxDistance;
            rayCastNode.CollisionMask = Convert.ToUInt32(layerMask);
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

            if (rayCastNode.IsColliding())
            {
                // Заполняем информацию о попадании
                hitInfo = new RaycastHit
                {
                    point = rayCastNode.GetCollisionPoint(),   // Точка попадания
                    normal = rayCastNode.GetCollisionNormal(), // Нормаль в точке попадания
                    distance = origin.DistanceTo(rayCastNode.GetCollisionPoint()), // Расстояние до точки попадания
                    collider = rayCastNode.GetCollider() as CollisionObject3D // Объект, в который попал луч
                };

                rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                return true; // Возвращаем true, если произошло столкновение
            }

            rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
            return false; // Возвращаем false, если столкновения не произошло
        }

        public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction, RayCast3D rayCastNode = null)
        {
            hitInfo = default; // Инициализация пустой структуры RaycastHit

            if (rayCastNode == null)
            {
                rayCastNode = rayCastNodeCached;
            }

            // Настраиваем RayCast ноду
            rayCastNode.Enabled = stayAlwaysRaycast; // Отключаем временно, чтобы задать параметры
            rayCastNode.GlobalTransform = new Transform3D(rayCastNode.GlobalTransform.Basis, start);
            rayCastNode.TargetPosition = end - start;
            rayCastNode.CollisionMask = Convert.ToUInt32(layerMask);
            rayCastNode.ExcludeParent = false; // Убедитесь, что это подходит под вашу логику

            rayCastNode.Enabled = true; // Включаем RayCast для выполнения проверки

            if (rayCastNode.IsColliding())
            {
                var collider = rayCastNode.GetCollider();

                // Проверяем, нужно ли учитывать триггеры
                if (queryTriggerInteraction == QueryTriggerInteraction.Ignore && collider is Area3D)
                {
                    rayCastNode.Enabled = false; // Отключаем RayCast
                    return false;
                }

                // Заполняем информацию о попадании
                hitInfo = new RaycastHit
                {
                    point = rayCastNode.GetCollisionPoint(),
                    normal = rayCastNode.GetCollisionNormal(),
                    distance = start.DistanceTo(rayCastNode.GetCollisionPoint()),
                    collider = collider as CollisionObject3D
                };

                rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
                return true;
            }

            rayCastNode.Enabled = stayShowRaycast; // Отключаем RayCast
            return false; // Если пересечений нет, возвращаем false
        }




/////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////
#region normal raycasts


        public static bool RaycastR(Vector3 origin, Vector3 direction, float maxDistance, uint layerMask, QueryTriggerInteraction queryTriggerInteraction)
        {
            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;

            if (spaceState != null)
            {
                // Конечная точка рейкаста
                Vector3 endPoint = origin + direction.Normalized() * maxDistance;

                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = origin,
                    To = endPoint,
                    CollideWithAreas = queryTriggerInteraction == QueryTriggerInteraction.Collide,
                    CollideWithBodies = queryTriggerInteraction != QueryTriggerInteraction.Ignore,
                    CollisionMask = layerMask,

                };

                // Выполняем рейкаст
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                if (result != null && result.Count > 0)
                {
                    // Проверяем, нужно ли включать триггеры
                    if (queryTriggerInteraction == QueryTriggerInteraction.Collide)
                    {
                        // Включаем триггеры без дополнительной фильтрации
                        return true;
                    }
                    else
                    {
                        // Исключаем триггеры (проверяем, не является ли объект StaticBody/Area)
                        var collider = result["collider"].As<Node3D>();
                        if (collider is StaticBody3D || collider is RigidBody3D)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }


        // static public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
        // {
        //     return defaultPhysicsScene.Raycast(origin, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        public static bool RaycastR(Vector3 origin, Vector3 direction, float maxDistance, uint layerMask)
        {
            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;

            if (spaceState != null)
            {
                // Конечная точка рейкаста
                Vector3 endPoint = origin + direction.Normalized() * maxDistance;

                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = origin,
                    To = endPoint,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = layerMask,

                };

                // Выполняем рейкаст
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                // Проверяем, есть ли пересечение
                return result.Count > 0;
            }

            return false;
        }


        // static public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.Raycast(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        // }

        public static bool RaycastR(Ray ray, out RaycastHit hitInfo, float maxDistance, uint layerMask, QueryTriggerInteraction queryTriggerInteraction)
        {
            hitInfo = default; // Инициализируем пустую структуру RaycastHit

            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;

            if (spaceState != null)
            {
                // Конечная точка рейкаста
                Vector3 endPoint = ray.origin + ray.direction.Normalized() * maxDistance;

                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = ray.origin,
                    To = endPoint,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = layerMask,

                };

                // Выполняем рейкаст
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                if (result != null && result.Count > 0)
                {
                    // Проверяем, нужно ли учитывать триггеры
                    if (queryTriggerInteraction == QueryTriggerInteraction.Ignore)
                    {
                        // Исключаем триггеры (узлы типа Area)
                        var collider = result["collider"].As<Node>();
                        if (!(collider is StaticBody3D || collider is RigidBody3D))
                        {
                            return false;
                        }
                    }

                    // Заполняем информацию о попадании
                    hitInfo = new RaycastHit
                    {
                        point = (Vector3)result["position"],
                        normal = (Vector3)result["normal"],
                        distance = ray.origin.DistanceTo((Vector3)result["position"]),
                        collider = result["collider"].As<CollisionObject3D>()
                    };

                    return true;
                }
            }

            return false;
        }


        static public bool RaycastR(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
        {
            return RaycastR(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        }

        static public bool RaycastR(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        {
            return RaycastR(ray.origin, ray.direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        }

        public static int RaycastNonAllocR(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask)
        {
            // Проверяем входные параметры
            if (results == null || results.Length == 0)
                return 0;

            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;
            if (spaceState == null)
                return 0;

            // Конечная точка рейкаста
            Vector3 endPoint = origin + direction.Normalized() * maxDistance;

            // Массив для результатов рейкаста
            var exclude = new Godot.Collections.Array<Godot.Rid>();

            int hitCount = 0;

            // Выполняем рейкаст в цикле, пока есть место в массиве результатов
            while (hitCount < results.Length)
            {
                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = origin,
                    To = endPoint,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = Convert.ToUInt32(layerMask),
                    Exclude = exclude
                };
                // Выполняем рейкаст
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                // Если ничего не найдено, выходим из цикла
                if (result == null || result.Count == 0)
                    break;

                // Заполняем структуру RaycastHit
                results[hitCount] = new RaycastHit
                {
                    point = (Vector3)result["position"],
                    normal = (Vector3)result["normal"],
                    distance = origin.DistanceTo((Vector3)result["position"]),
                    collider = result["collider"].As<CollisionObject3D>()
                };

                // Увеличиваем счётчик попаданий
                hitCount++;

                // Добавляем объект в список исключений, чтобы не пересекаться с ним повторно
                exclude.Add(result["collider"].AsRid());
            }

            // Возвращаем количество попаданий
            return hitCount;
        }

        public static bool RaycastR(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        {
            hitInfo = default; // Инициализируем структуру RaycastHit

            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;
            if (spaceState == null)
                return false;

            // Нормализуем направление и вычисляем конечную точку рейкаста
            Vector3 endPoint = origin + direction.Normalized() * maxDistance;

            PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = origin,
                    To = endPoint,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = Convert.ToUInt32(layerMask),
                    //Exclude = exclude
                };

            // Выполняем рейкаст
            var result = spaceState.IntersectRay(physicsRayQueryParameters3D);
            if (result != null && result.Count > 0)
            {
                // Проверяем, нужно ли учитывать триггеры
                if (queryTriggerInteraction == QueryTriggerInteraction.Ignore)
                {
                    // Исключаем триггеры (узлы типа Area)
                    var collider = result["collider"].As<Node>();
                    if (!(collider is StaticBody3D || collider is RigidBody3D))
                    {
                        return false;
                    }
                }

                // Заполняем информацию о попадании
                hitInfo = new RaycastHit
                {
                    point = (Vector3)result["position"],
                    normal = (Vector3)result["normal"],
                    distance = origin.DistanceTo((Vector3)result["position"]),
                    collider = result["collider"].As<CollisionObject3D>()
                };

                return true;
            }

            return false; // Ничего не найдено
        }


        public static bool RaycastR(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
        {
            hitInfo = default; // Инициализируем пустую структуру RaycastHit

            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;

            if (spaceState != null)
            {
                // Нормализуем направление и вычисляем конечную точку рейкаста
                Vector3 endPoint = origin + direction.Normalized() * maxDistance;

                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = origin,
                    To = endPoint,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = Convert.ToUInt32(layerMask),
                    //Exclude = exclude
                };

                // Выполняем рейкаст
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                if (result != null && result.Count > 0)
                {
                    // Заполняем информацию о попадании
                    hitInfo = new RaycastHit
                    {
                        point = (Vector3)result["position"],   // Точка попадания
                        normal = (Vector3)result["normal"],    // Нормаль в точке попадания
                        distance = origin.DistanceTo((Vector3)result["position"]), // Расстояние до точки попадания
                        collider = result["collider"].As<CollisionObject3D>()  // Объект, в который попал луч
                    };

                    return true; // Возвращаем true, если произошло столкновение
                }
            }

            return false; // Возвращаем false, если столкновения не произошло
        }

        public static bool LinecastR(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        {
            hitInfo = default; // Инициализация пустой структуры RaycastHit

            // Получаем PhysicsDirectSpaceState из текущего мира
            var spaceState = (Engine.GetMainLoop() as SceneTree)?.Root.World3D.DirectSpaceState;

            if (spaceState != null)
            {
                PhysicsRayQueryParameters3D physicsRayQueryParameters3D = new PhysicsRayQueryParameters3D()
                {
                    From = start,
                    To = end,
                    CollideWithAreas = true,
                    CollideWithBodies = true,
                    CollisionMask = Convert.ToUInt32(layerMask),
                    //Exclude = exclude
                };
                // Выполняем рейкаст от точки start до точки end
                var result = spaceState.IntersectRay(physicsRayQueryParameters3D);

                if (result != null && result.Count > 0)
                {
                    // Проверяем, нужно ли учитывать триггеры
                    if (queryTriggerInteraction == QueryTriggerInteraction.Ignore)
                    {
                        // Исключаем триггеры (узлы типа Area)
                        var collider = result["collider"].As<Node>();
                        if (!(collider is StaticBody3D || collider is RigidBody3D))
                        {
                            return false;
                        }
                    }

                    // Заполняем информацию о попадании
                    hitInfo = new RaycastHit
                    {
                        point = (Vector3)result["position"],
                        normal = (Vector3)result["normal"],
                        distance = start.DistanceTo((Vector3)result["position"]),
                        collider = result["collider"].As<CollisionObject3D>()
                    };

                    return true;
                }
            }

            return false; // Если пересечений нет, возвращаем false
        }

#endregion


        ////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////////

        #region shit3
        // static public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Raycast(Vector3 origin, Vector3 direction)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }




        //         static public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, out hitInfo, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, out hitInfo, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool Raycast(Ray ray, float maxDistance, int layerMask)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Raycast(Ray ray, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Raycast(Ray ray)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }







        //         static public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, out hitInfo, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Raycast(Ray ray, out RaycastHit hitInfo)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, out hitInfo, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool Linecast(Vector3 start, Vector3 end, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             Vector3 dir = end - start;
        //             return defaultPhysicsScene.Raycast(start, dir, dir.magnitude, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool Linecast(Vector3 start, Vector3 end, int layerMask)
        //         {
        //             return Linecast(start, end, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Linecast(Vector3 start, Vector3 end)
        //         {
        //             return Linecast(start, end, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }



        //         static public bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask)
        //         {
        //             return Linecast(start, end, out hitInfo, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo)
        //         {
        //             return Linecast(start, end, out hitInfo, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }



        //         public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             float dirLength = direction.magnitude;
        //             if (dirLength > float.Epsilon)
        //             {
        //                 Vector3 normalizedDirection = direction / dirLength;
        //                 Ray ray = new Ray(origin, normalizedDirection);
        //                 return Internal_RaycastAll(defaultPhysicsScene, ray, maxDistance, layerMask, queryTriggerInteraction);
        //             }
        //             else
        //             {
        //                 return new RaycastHit[0];
        //             }
        //         }


        //         public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
        //         {
        //             return RaycastAll(origin, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance)
        //         {
        //             return RaycastAll(origin, direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction)
        //         {
        //             return RaycastAll(origin, direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return RaycastAll(ray.origin, ray.direction, maxDistance, layerMask, queryTriggerInteraction);
        //         }

        //         // This is not actually called by native code, but needs the 
        //         // attribute as it is called by reflection from GraphicsRaycaster.cs, to avoid a hard
        //         // dependency to this module.


        //         static public RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask)
        //         {
        //             return RaycastAll(ray.origin, ray.direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public RaycastHit[] RaycastAll(Ray ray, float maxDistance)
        //         {
        //             return RaycastAll(ray.origin, ray.direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public RaycastHit[] RaycastAll(Ray ray)
        //         {
        //             return RaycastAll(ray.origin, ray.direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, results, maxDistance, layerMask, queryTriggerInteraction);
        //         }

        //         // This is not actually called by native code, but needs the 
        //         // attribute as it is called by reflection from GraphicsRaycaster.cs, to avoid a hard
        //         // dependency to this module.


        //         static public int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, results, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public int RaycastNonAlloc(Ray ray, RaycastHit[] results)
        //         {
        //             return defaultPhysicsScene.Raycast(ray.origin, ray.direction, results, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, results, maxDistance, layerMask, queryTriggerInteraction);
        //         }





        //         static public int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, results, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results)
        //         {
        //             return defaultPhysicsScene.Raycast(origin, direction, results, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }
        #endregion

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////

        #region shit2
        // static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             RaycastHit hit;
        //             return defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, out hit, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo)
        //         {
        //             return CapsuleCast(point1, point2, radius, direction, out hitInfo, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
        //         {
        //             return SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
        //         {
        //             return SphereCast(origin, radius, direction, out hitInfo, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo)
        //         {
        //             return SphereCast(origin, radius, direction, out hitInfo, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool SphereCast(Ray ray, float radius, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             RaycastHit hitInfo;
        //             return SphereCast(ray.origin, radius, ray.direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool SphereCast(Ray ray, float radius, float maxDistance, int layerMask)
        //         {
        //             return SphereCast(ray, radius, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Ray ray, float radius, float maxDistance)
        //         {
        //             return SphereCast(ray, radius, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Ray ray, float radius)
        //         {
        //             return SphereCast(ray, radius, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return SphereCast(ray.origin, radius, ray.direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask)
        //         {
        //             return SphereCast(ray, radius, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance)
        //         {
        //             return SphereCast(ray, radius, out hitInfo, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo)
        //         {
        //             return SphereCast(ray, radius, out hitInfo, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, [DefaultValue("Quaternion.identity")] Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             RaycastHit hitInfo;
        //             return defaultPhysicsScene.BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask)
        //         {
        //             return BoxCast(center, halfExtents, direction, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance)
        //         {
        //             return BoxCast(center, halfExtents, direction, orientation, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation)
        //         {
        //             return BoxCast(center, halfExtents, direction, orientation, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction)
        //         {
        //             return BoxCast(center, halfExtents, direction, Quaternion.identity, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }

        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, [DefaultValue("Quaternion.identity")] Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
        //         {
        //             return defaultPhysicsScene.BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, layerMask, queryTriggerInteraction);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask)
        //         {
        //             return BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance)
        //         {
        //             return BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation)
        //         {
        //             return BoxCast(center, halfExtents, direction, out hitInfo, orientation, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }


        //         static public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo)
        //         {
        //             return BoxCast(center, halfExtents, direction, out hitInfo, Quaternion.identity, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        //         }
        #endregion

        #region shit
        // [FreeFunction("Physics::CapsuleCastAll")]
        // extern private static RaycastHit[] Query_CapsuleCastAll(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

        // public static RaycastHit[] CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     float dirLength = direction.magnitude;
        //     if (dirLength > float.Epsilon)
        //     {
        //         Vector3 normalizedDirection = direction / dirLength;

        //         return Query_CapsuleCastAll(defaultPhysicsScene, point1, point2, radius, normalizedDirection, maxDistance, layerMask, queryTriggerInteraction);
        //     }
        //     else
        //     {
        //         return new RaycastHit[0];
        //     }
        // }

        // 
        // public static RaycastHit[] CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask)
        // {
        //     return CapsuleCastAll(point1, point2, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static RaycastHit[] CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance)
        // {
        //     return CapsuleCastAll(point1, point2, radius, direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static RaycastHit[] CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction)
        // {
        //     return CapsuleCastAll(point1, point2, radius, direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::SphereCastAll")]
        // extern private static RaycastHit[] Query_SphereCastAll(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

        // public static RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     float dirLength = direction.magnitude;
        //     if (dirLength > float.Epsilon)
        //     {
        //         Vector3 normalizedDirection = direction / dirLength;

        //         return Query_SphereCastAll(defaultPhysicsScene, origin, radius, normalizedDirection, maxDistance, layerMask, queryTriggerInteraction);
        //     }
        //     else
        //     {
        //         return new RaycastHit[0];
        //     }
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask)
        // {
        //     return SphereCastAll(origin, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance)
        // {
        //     return SphereCastAll(origin, radius, direction, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Vector3 origin, float radius, Vector3 direction)
        // {
        //     return SphereCastAll(origin, radius, direction, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // static public RaycastHit[] SphereCastAll(Ray ray, float radius,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return SphereCastAll(ray.origin, radius, ray.direction, maxDistance, layerMask, queryTriggerInteraction);
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Ray ray, float radius, float maxDistance, int layerMask)
        // {
        //     return SphereCastAll(ray, radius, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Ray ray, float radius, float maxDistance)
        // {
        //     return SphereCastAll(ray, radius, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public RaycastHit[] SphereCastAll(Ray ray, float radius)
        // {
        //     return SphereCastAll(ray, radius, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::OverlapCapsule")]
        // extern private static Collider[] OverlapCapsule_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
        // public static Collider[] OverlapCapsule(Vector3 point0, Vector3 point1, float radius, [DefaultValue("AllLayers")] int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return OverlapCapsule_Internal(defaultPhysicsScene, point0, point1, radius, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static Collider[] OverlapCapsule(Vector3 point0, Vector3 point1, float radius, int layerMask)
        // {
        //     return OverlapCapsule(point0, point1, radius, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static Collider[] OverlapCapsule(Vector3 point0, Vector3 point1, float radius)
        // {
        //     return OverlapCapsule(point0, point1, radius, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::OverlapSphere")]
        // extern private static Collider[] OverlapSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
        // public static Collider[] OverlapSphere(Vector3 position, float radius, [DefaultValue("AllLayers")] int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return OverlapSphere_Internal(defaultPhysicsScene, position, radius, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static Collider[] OverlapSphere(Vector3 position, float radius, int layerMask)
        // {
        //     return OverlapSphere(position, radius, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static Collider[] OverlapSphere(Vector3 position, float radius)
        // {
        //     return OverlapSphere(position, radius, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [NativeName("Simulate")]
        // extern internal static void Simulate_Internal(PhysicsScene physicsScene, float step, SimulationStage stages, SimulationOption options);

        // public static void Simulate(float step)
        // {
        //     if (simulationMode != SimulationMode.Script)
        //     {
        //         Debug.LogWarning("Physics.Simulate(...) was called but simulation mode is not set to Script. You should set simulation mode to Script first before calling this function therefore the simulation was not run.");
        //         return;
        //     }

        //     Simulate_Internal(defaultPhysicsScene, step, SimulationStage.All, SimulationOption.All);
        // }

        // [NativeName("InterpolateBodies")]
        // extern internal static void InterpolateBodies_Internal(PhysicsScene physicsScene);

        // [NativeName("ResetInterpolatedTransformPosition")]
        // extern internal static void ResetInterpolationPoses_Internal(PhysicsScene physicsScene);

        // extern public static void SyncTransforms();
        // extern public static bool autoSyncTransforms { get; set; }
        // extern public static bool reuseCollisionCallbacks { get; set; }

        // [FreeFunction("Physics::ComputePenetration")]
        // extern private static bool Query_ComputePenetration([NotNull] Collider colliderA, Vector3 positionA, Quaternion rotationA, [NotNull] Collider colliderB, Vector3 positionB, Quaternion rotationB, ref Vector3 direction, ref float distance);

        // public static bool ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, out Vector3 direction, out float distance)
        // {
        //     direction = Vector3.zero;
        //     distance = 0f;
        //     return Query_ComputePenetration(colliderA, positionA, rotationA, colliderB, positionB, rotationB, ref direction, ref distance);
        // }

        // [FreeFunction("Physics::ClosestPoint")]
        // extern private static Vector3 Query_ClosestPoint([NotNull] Collider collider, Vector3 position, Quaternion rotation, Vector3 point);

        // public static Vector3 ClosestPoint(Vector3 point, Collider collider, Vector3 position, Quaternion rotation)
        // {
        //     return Query_ClosestPoint(collider, position, rotation, point);
        // }

        // [StaticAccessor("GetPhysicsManager()")]
        // public extern static float interCollisionDistance { [NativeName("GetClothInterCollisionDistance")] get; [NativeName("SetClothInterCollisionDistance")] set; }

        // [StaticAccessor("GetPhysicsManager()")]
        // public extern static float interCollisionStiffness { [NativeName("GetClothInterCollisionStiffness")] get; [NativeName("SetClothInterCollisionStiffness")] set; }

        // [StaticAccessor("GetPhysicsManager()")]
        // public extern static bool interCollisionSettingsToggle { [NativeName("GetClothInterCollisionSettingsToggle")] get; [NativeName("SetClothInterCollisionSettingsToggle")] set; }

        // extern public static Vector3 clothGravity { [ThreadSafe] get; set; }

        // public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, [DefaultValue("AllLayers")] int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.OverlapSphere(position, radius, results, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask)
        // {
        //     return OverlapSphereNonAlloc(position, radius, results, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results)
        // {
        //     return OverlapSphereNonAlloc(position, radius, results, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::SphereTest")]
        // extern private static bool CheckSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
        // public static bool CheckSphere(Vector3 position, float radius,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return CheckSphere_Internal(defaultPhysicsScene, position, radius, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static bool CheckSphere(Vector3 position, float radius, int layerMask)
        // {
        //     return CheckSphere(position, radius, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static bool CheckSphere(Vector3 position, float radius)
        // {
        //     return CheckSphere(position, radius, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask)
        // {
        //     return CapsuleCastNonAlloc(point1, point2, radius, direction, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results, float maxDistance)
        // {
        //     return CapsuleCastNonAlloc(point1, point2, radius, direction, results, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, RaycastHit[] results)
        // {
        //     return CapsuleCastNonAlloc(point1, point2, radius, direction, results, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.SphereCast(origin, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
        // }

        // 
        // static public int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask)
        // {
        //     return SphereCastNonAlloc(origin, radius, direction, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance)
        // {
        //     return SphereCastNonAlloc(origin, radius, direction, results, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results)
        // {
        //     return SphereCastNonAlloc(origin, radius, direction, results, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // static public int SphereCastNonAlloc(Ray ray, float radius, RaycastHit[] results,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return SphereCastNonAlloc(ray.origin, radius, ray.direction, results, maxDistance, layerMask, queryTriggerInteraction);
        // }

        // 
        // static public int SphereCastNonAlloc(Ray ray, float radius, RaycastHit[] results, float maxDistance, int layerMask)
        // {
        //     return SphereCastNonAlloc(ray, radius, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public int SphereCastNonAlloc(Ray ray, float radius, RaycastHit[] results, float maxDistance)
        // {
        //     return SphereCastNonAlloc(ray, radius, results, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // static public int SphereCastNonAlloc(Ray ray, float radius, RaycastHit[] results)
        // {
        //     return SphereCastNonAlloc(ray, radius, results, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::CapsuleTest")]
        // extern private static bool CheckCapsule_Internal(PhysicsScene physicsScene, Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
        // public static bool CheckCapsule(Vector3 start, Vector3 end, float radius,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return CheckCapsule_Internal(defaultPhysicsScene, start, end, radius, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask)
        // {
        //     return CheckCapsule(start, end, radius, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static bool CheckCapsule(Vector3 start, Vector3 end, float radius)
        // {
        //     return CheckCapsule(start, end, radius, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::BoxTest")]
        // extern private static bool CheckBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction);
        // public static bool CheckBox(Vector3 center, Vector3 halfExtents, [DefaultValue("Quaternion.identity")] Quaternion orientation,  int layermask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return CheckBox_Internal(defaultPhysicsScene, center, halfExtents, orientation, layermask, queryTriggerInteraction);
        // }

        // 
        // public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask)
        // {
        //     return CheckBox(center, halfExtents, orientation, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation)
        // {
        //     return CheckBox(center, halfExtents, orientation, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static bool CheckBox(Vector3 center, Vector3 halfExtents)
        // {
        //     return CheckBox(center, halfExtents, Quaternion.identity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::OverlapBox")]
        // extern private static Collider[] OverlapBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction);
        // public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, [DefaultValue("Quaternion.identity")] Quaternion orientation, [DefaultValue("AllLayers")] int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return OverlapBox_Internal(defaultPhysicsScene, center, halfExtents, orientation, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask)
        // {
        //     return OverlapBox(center, halfExtents, orientation, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation)
        // {
        //     return OverlapBox(center, halfExtents, orientation, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static Collider[] OverlapBox(Vector3 center, Vector3 halfExtents)
        // {
        //     return OverlapBox(center, halfExtents, Quaternion.identity, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, [DefaultValue("Quaternion.identity")] Quaternion orientation, [DefaultValue("AllLayers")] int mask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.OverlapBox(center, halfExtents, results, orientation, mask, queryTriggerInteraction);
        // }

        // 
        // public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation, int mask)
        // {
        //     return OverlapBoxNonAlloc(center, halfExtents, results, orientation, mask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results, Quaternion orientation)
        // {
        //     return OverlapBoxNonAlloc(center, halfExtents, results, orientation, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Collider[] results)
        // {
        //     return OverlapBoxNonAlloc(center, halfExtents, results, Quaternion.identity, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results, [DefaultValue("Quaternion.identity")] Quaternion orientation,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.BoxCast(center, halfExtents, direction, results, orientation, maxDistance, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results, Quaternion orientation)
        // {
        //     return BoxCastNonAlloc(center, halfExtents, direction, results, orientation, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results, Quaternion orientation, float maxDistance)
        // {
        //     return BoxCastNonAlloc(center, halfExtents, direction, results, orientation, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results, Quaternion orientation, float maxDistance, int layerMask)
        // {
        //     return BoxCastNonAlloc(center, halfExtents, direction, results, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, RaycastHit[] results)
        // {
        //     return BoxCastNonAlloc(center, halfExtents, direction, results, Quaternion.identity, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [FreeFunction("Physics::BoxCastAll")]
        // private static extern RaycastHit[] Internal_BoxCastAll(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

        // public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, [DefaultValue("Quaternion.identity")] Quaternion orientation,  float maxDistance,  int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     float dirLength = direction.magnitude;
        //     if (dirLength > float.Epsilon)
        //     {
        //         Vector3 normalizedDirection = direction / dirLength;

        //         return Internal_BoxCastAll(defaultPhysicsScene, center, halfExtents, normalizedDirection, orientation, maxDistance, layerMask, queryTriggerInteraction);
        //     }
        //     else
        //     {
        //         return new RaycastHit[0];
        //     }
        // }

        // 
        // public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask)
        // {
        //     return BoxCastAll(center, halfExtents, direction, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance)
        // {
        //     return BoxCastAll(center, halfExtents, direction, orientation, maxDistance, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation)
        // {
        //     return BoxCastAll(center, halfExtents, direction, orientation, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static RaycastHit[] BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction)
        // {
        //     return BoxCastAll(center, halfExtents, direction, Quaternion.identity, Mathf.Infinity, DefaultRaycastLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, [DefaultValue("AllLayers")] int layerMask,  QueryTriggerInteraction queryTriggerInteraction)
        // {
        //     return defaultPhysicsScene.OverlapCapsule(point0, point1, radius, results, layerMask, queryTriggerInteraction);
        // }

        // 
        // public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results, int layerMask)
        // {
        //     return OverlapCapsuleNonAlloc(point0, point1, radius, results, layerMask, QueryTriggerInteraction.UseGlobal);
        // }

        // 
        // public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Collider[] results)
        // {
        //     return OverlapCapsuleNonAlloc(point0, point1, radius, results, AllLayers, QueryTriggerInteraction.UseGlobal);
        // }

        // [StaticAccessor("GetPhysicsManager()")]
        // [ThreadSafe]
        // public static extern void BakeMesh(int meshID, bool convex, MeshColliderCookingOptions cookingOptions);

        // public static void BakeMesh(int meshID, bool convex)
        // {
        //     BakeMesh(meshID, convex, MeshColliderCookingOptions.CookForFasterSimulation |
        //                              MeshColliderCookingOptions.EnableMeshCleaning |
        //                              MeshColliderCookingOptions.WeldColocatedVertices |
        //                              MeshColliderCookingOptions.UseFastMidphase);
        // }

        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // internal static extern bool ConnectPhysicsSDKVisualDebugger();

        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // internal static extern void DisconnectPhysicsSDKVisualDebugger();

        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // extern internal static Collider GetColliderByInstanceID(int instanceID);

        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // internal static extern Component GetBodyByInstanceID(int instanceID);

        // [ThreadSafe]
        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // internal static extern uint TranslateTriangleIndexFromID(int instanceID, uint faceIndex);

        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // private static extern void SendOnCollisionEnter(Component component, Collision collision);
        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // private static extern void SendOnCollisionStay(Component component, Collision collision);
        // [StaticAccessor("PhysicsManager", StaticAccessorType.DoubleColon)]
        // private static extern void SendOnCollisionExit(Component component, Collision collision);
        #endregion
    }
}
