using System.Collections;
using System.Collections.Generic;
using CrossGodot;
using Godot;
using Godot.Collections;
using UnityMockAnalog.Physics;
using UnityMockAnalog.Raycast;
using static SecuredSpace.Important.Raven.PhysicsUtil;

namespace SecuredSpace.Important.Raven
{
    public class SuspensionRay
    {
        // ... (свойства без изменений API)
        public bool hadPreviousCollision;
        public bool hasCollision;
        public GodotRaycastHit rayHit;
        public LayerMask layerMask;
        public Vector3 surfaceVelocity;
        public Vector3 velocity;
        public float compression;
        private Vector3 origin;
        private Vector3 direction;
        private ChassisConfigComponent chassisConfig;
        private ChassisComponent chassis; // Оставлено для будущих нужд, но SpringCoeff теперь приходит извне
        private Vector3 globalOrigin;
        private Vector3 globalDirection;
        private float prevCompression;
        private float damping;
        private float nextRaycastUpdateTime;
        private GodotRaycastHit lastRayHit;
        private bool lastCollision;

        // Изменено: RayCast -> RayCast3D
        private Godot.RayCast3D rayCastNodeStorage = null;

        // Изменено: RayCast -> RayCast3D
        private Godot.RayCast3D rayCastNodeCached
        {
            get
            {
                if (rayCastNodeStorage == null)
                {
                    // Изменено: RayCast -> RayCast3D
                    rayCastNodeStorage = new RayCast3D();
                    GodotRootStorage.globalRoot.AddChild(rayCastNodeStorage);
                    // rayCastNodeStorage.DebugShapeThickness = 5; // Это свойство удалено в Godot 4
                }
                return rayCastNodeStorage;
            }
        }

        public SuspensionRay(ProxyRigidbody body, Vector3 origin, Vector3 direction, ChassisConfigComponent chassisConfig, ChassisComponent chassis, float damping)
        {
            this.rigidbody = body;
            this.origin = origin;
            this.direction = direction;
            this.chassisConfig = chassisConfig;
            this.chassis = chassis;
            this.damping = damping;
            this.ConvertToGlobal();
            this.rayHit.distance = chassisConfig.MaxRayLength;
            this.rayHit.point = this.globalOrigin + (this.globalDirection * chassisConfig.MaxRayLength);
        }

        // Метод теперь принимает springCoeff
        public void ApplySpringForce(float dt, float springCoeff)
        {
            this.compression = this.chassisConfig.MaxRayLength - this.rayHit.distance;
            float dampingForce = ((this.compression - this.prevCompression) * this.damping) / dt;
            // Используем переданный springCoeff вместо this.chassis.SpringCoeff
            float springForce = Mathf.Max(0f, (springCoeff * this.compression) + dampingForce);

            // Use the safe extension method for applying force
            this.rigidbody.AddForceAtPositionSafe(this.globalDirection * -springForce, this.globalOrigin);
            
            // this.compression = this.chassisConfig.MaxRayLength - this.rayHit.distance;
            // float num = ((this.compression - this.prevCompression) * this.damping) / dt;
            // float num2 = Mathf.Max((float)((this.chassis.SpringCoeff * this.compression) + num), (float)0f);
            // this.rigidbody.AddForceAtPositionSafe(this.globalDirection * -num2, this.globalOrigin);
        }

        private void CalculateSurfaceVelocity()
        {
            var hitBody = this.rayHit.rigidbody;
            this.surfaceVelocity = (hitBody == null) ? Vector3.Zero : hitBody.GetLinearVelocityAtLocalPoint(hitBody.ToLocal(this.rayHit.point));

            // this.surfaceVelocity = (this.rayHit.rigidbody == null) ? Vector3.Zero : this.rayHit.rigidbody.GetPointVelocity(this.rayHit.point);
        }

        private bool ContinuousRayCast(Vector3 from, Vector3 dir, out GodotRaycastHit hit, float range, uint mask, float period)
        {
            if ((Time.GetTicksMsec() / 1000f) <= this.nextRaycastUpdateTime)
            {
                hit = this.lastRayHit;
                return this.lastCollision;
            }

            // Изменено: GetWorld() -> GetWorld3D()
            var spaceState = rigidbody.GetWorld3D().DirectSpaceState;
            Vector3 to = from + dir * range;
            
            // Exclude the tank itself from the raycast
            // Изменено: Список исключений теперь принимает Array<Rid>
            var exclude = new Godot.Collections.Array<Rid> { rigidbody.targetRigidbbody.GetRid() };
            
            // Изменено: API IntersectRay
            var query = PhysicsRayQueryParameters3D.Create(from, to, mask, exclude);
            var result = spaceState.IntersectRay(query);

            if (result.Count > 0)
            {
                this.lastCollision = true;
                this.lastRayHit = new GodotRaycastHit
                {
                    // // Изменено: Доступ к результатам по PhysicsServer3D.RayResult
                    // point = (Vector3)result[PhysicsServer3D.RayResult.Position],
                    // normal = (Vector3)result[PhysicsServer3D.RayResult.Normal],
                    // // Изменено: CollisionObject -> CollisionObject3D
                    // collider = (CollisionObject3D)result[PhysicsServer3D.RayResult.Collider],
                    // distance = from.DistanceTo((Vector3)result[PhysicsServer3D.RayResult.Position])
                    point = (Vector3)result["position"],
                    normal = (Vector3)result["normal"],
                    collider = (CollisionObject3D)result["collider"],
                    distance = from.DistanceTo((Vector3)result["position"])
                };
            }
            else
            {
                this.lastCollision = false;
                this.lastRayHit = new GodotRaycastHit(); // Reset
            }
            
            hit = this.lastRayHit;
            this.nextRaycastUpdateTime = (Time.GetTicksMsec() / 1000f) + period;
            return this.lastCollision;

            // if (TimeService.timeSinceLevelLoad <= this.nextRaycastUpdateTime)
            // {
            //     rayHit = this.lastRayHit;
            //     return this.lastCollision;
            // }
            // this.lastCollision = Physics.Raycast(ray, out this.lastRayHit, range, layerMask, QueryTriggerInteraction.Ignore, true, chassisConfig.rigidbody, rayCastNodeCached);
            // rayHit = this.lastRayHit;
            // this.nextRaycastUpdateTime = TimeService.timeSinceLevelLoad + period;
            // return this.lastCollision;
        }

        private void ConvertToGlobal()
        {
            // Изменено: .basis -> .Basis
            this.globalDirection = this.rigidbody.GlobalTransform.Basis.Xform(this.direction);
            this.globalOrigin = this.rigidbody.ToGlobal(this.origin);
        }

        public Vector3 GetGlobalDirection() =>
            this.globalDirection;

        public Vector3 GetGlobalOrigin() =>
            this.globalOrigin;

        private void Raycast(float updatePeriod)
        {
            ConvertToGlobal();
            this.prevCompression = this.chassisConfig.MaxRayLength - this.rayHit.distance;
            this.hasCollision = ContinuousRayCast(this.globalOrigin, this.globalDirection, out this.rayHit, this.chassisConfig.MaxRayLength, (uint)this.layerMask.value, updatePeriod);

            // this.ConvertToGlobal();
            // this.prevCompression = this.chassisConfig.MaxRayLength - this.rayHit.distance;
            // this.hadPreviousCollision = this.hasCollision;
            // this.hasCollision = this.ContinuousRayCast(new Ray(this.globalOrigin, this.globalDirection), out this.rayHit, this.chassisConfig.MaxRayLength, (int)this.layerMask, updatePeriod);
        }

        public void ResetContinuousRaycast()
        {
            this.nextRaycastUpdateTime = 0f;
        }

        public void Update(float dt, float updatePeriod)
        {
            this.Raycast(updatePeriod);
            if (this.hasCollision)
            {
                // Применение силы пружины перенесено в Track.cs, чтобы передать springCoeff
                CalculateSurfaceVelocity();
                this.velocity = this.rigidbody.GetLinearVelocityAtLocalPoint(this.rigidbody.ToLocal(this.rayHit.point));
            }
            else
            {
                this.surfaceVelocity = Vector3.Zero;
                this.velocity = Vector3.Zero;
                this.rayHit.distance = this.chassisConfig.MaxRayLength;
                this.rayHit.point = this.globalOrigin + (this.globalDirection * this.chassisConfig.MaxRayLength);
            }

            // this.Raycast(updatePeriod);
            // if (this.hasCollision)
            // {
            //     this.ApplySpringForce(dt);
            //     this.CalculateSurfaceVelocity();
            //     this.velocity = this.rigidbody.GetPointVelocity(this.rayHit.point);
            // }
            // else
            // {
            //     this.surfaceVelocity = Vector3.Zero;
            //     this.velocity = Vector3.Zero;
            //     this.rayHit.distance = this.chassisConfig.MaxRayLength;
            //     this.rayHit.point = this.globalOrigin + (this.globalDirection * this.chassisConfig.MaxRayLength);
            // }
        }

        public ProxyRigidbody rigidbody { private get; set; }
    }
}
