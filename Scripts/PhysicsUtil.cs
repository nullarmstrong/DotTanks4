using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CrossGodot;
using Godot;
using Godot.Collections;
using UnityMockAnalog.Physics;
using UnityMockAnalog.Raycast;

namespace SecuredSpace.Important.Raven
{
    public static class PhysicsUtil
    {
        private const float HIT_EPS = 0.001f;
        private static readonly RaycastHit[] raycastResults = new RaycastHit[0x3e8];

        public struct GodotRaycastHit
    {
        public Vector3 point;
        public Vector3 normal;
        // Изменено: CollisionObject -> CollisionObject3D
        public CollisionObject3D collider;
        public float distance;
        // Изменено: RigidBody -> RigidBody3D
        public RigidBody3D rigidbody => collider as RigidBody3D;
    }

        // Изменено: RigidBody -> RigidBody3D
        public static Vector3 GetLinearVelocityAtLocalPoint(this RigidBody3D body, Vector3 localPoint)
        {
            // r is the vector from the center of mass to the local point in world space.
            // We transform the local point vector by the body's basis to get this offset in world coordinates.
            // Изменено: .basis -> .Basis
            Vector3 r = body.GlobalTransform.Basis.Xform(localPoint);

            // The velocity of the point is the body's linear velocity plus the tangential velocity
            // from rotation, which is calculated as the cross product of angular velocity and the offset vector r.
            return body.LinearVelocity + body.AngularVelocity.Cross(r);
        }
        // Extension method to safely apply force at a world position
        // Изменено: RigidBody -> RigidBody3D
        public static void AddForceAtPositionSafe(this RigidBody3D rigidbody, Vector3 force, Vector3 position)
        {
            if (!IsValidVector3(force) || !IsValidVector3(position)) return;

            // Godot's AddForce requires a position relative to the body's origin
            // Изменено: .origin -> .Origin
            Vector3 localPos = position - rigidbody.GlobalTransform.Origin;
            // Изменено: AddForce -> ApplyForce
            rigidbody.ApplyForce(force, localPos);
        }

        // Изменено: RigidBody -> RigidBody3D
        public static void AddForceSafe(this RigidBody3D rigidbody, Vector3 force)
        {
            if (!IsValidVector3(force)) return;
            // Изменено: AddCentralForce -> ApplyCentralForce
            rigidbody.ApplyCentralForce(force);
        }
        
        // Изменено: RigidBody -> RigidBody3D
        public static void AddTorqueSafe(this RigidBody3D rigidbody, Vector3 torque)
        {
            if (!IsValidVector3(torque)) return;
            // Z-component of torque is inverted for right-handed system
            // Изменено: AddTorque -> ApplyTorque, .x, .y, .z -> .X, .Y, .Z
            rigidbody.ApplyTorque(new Vector3(torque.X, torque.Y, -torque.Z));
        }

        public static Vector3 GetLinearVelocityAtLocalPoint(this ProxyRigidbody body, Vector3 localPoint)
        {
            // r is the vector from the center of mass to the local point in world space.
            // We transform the local point vector by the body's basis to get this offset in world coordinates.
            // Изменено: .basis -> .Basis
            Vector3 r = body.GlobalTransform.Basis.Xform(localPoint);

            // The velocity of the point is the body's linear velocity plus the tangential velocity
            // from rotation, which is calculated as the cross product of angular velocity and the offset vector r.
            return body.LinearVelocity + body.AngularVelocity.Cross(r);
        }


        public static void AddForceAtPositionSafe(this ProxyRigidbody rigidbody, Vector3 force, Vector3 position)
        {
            if (!IsValidVector3(force) || !IsValidVector3(position)) return;

            // Godot's AddForce requires a position relative to the body's origin
            // Изменено: .origin -> .Origin
            Vector3 localPos = position - rigidbody.GlobalTransform.Origin;
            // Изменено: AddForce -> ApplyForce
            rigidbody.AddForce(force, localPos);


            // if (!IsValidVector3(force))
            // {
                
            // }
            // else if (!IsValidVector3(position))
            // {
                
            // }
            // else
            // {
            //     rigidbody.AddForce(force, position);
            // }
        }

        public static void AddForceSafe(this ProxyRigidbody rigidbody, Vector3 force)
        {
            if (!IsValidVector3(force)) return;
            // Изменено: AddCentralForce -> ApplyCentralForce
            rigidbody.AddCentralForce(force);


            // if (!IsValidVector3(force))
            // {

            // }
            // else
            // {
            //     rigidbody.AddCentralForce(force);
            // }
        }

        public static void AddRelativeTorqueSafe(this ProxyRigidbody rigidbody, Vector3 relativeTorque)
        {
            if (!IsValidVector3(relativeTorque))
            {
                
            }
            else
            {
                // Изменено: ApplyTorqueImpulse (уже был правильным)
                rigidbody.ApplyTorqueImpulse((relativeTorque));
            }
        }

        public static void AddTorqueSafe(this ProxyRigidbody rigidbody, Vector3 torque)
        {
            if (!IsValidVector3(torque)) return;
            // Z-component of torque is inverted for right-handed system
            // Изменено: AddTorque -> ApplyTorque, .x, .y, .z -> .X, .Y, .Z
            rigidbody.AddTorque(new Vector3(torque.X, torque.Y, -torque.Z));


            // if (!IsValidVector3(torque))
            // {

            // }
            // else
            // {
            //     rigidbody.AddTorque(torque);
            // }
        }

        public static void AddTorqueSafe(this ProxyRigidbody rigidbody, float x, float y, float z)
        {
            Vector3 torque = new Vector3(x, y, z);
            if (!IsValidVector3(torque)) return;
            // Z-component of torque is inverted for right-handed system
            // Изменено: AddTorque -> ApplyTorque, .x, .y, .z -> .X, .Y, .Z
            rigidbody.AddTorque(new Vector3(torque.X, torque.Y, -torque.Z));
        }

        // public static Vector3 GetPulledHitPoint(RaycastHit hitInfo) =>
        //     hitInfo.point + (0.001f * new Vector3(hitInfo.normal).Normalized());

        public static bool InsiderRaycast(Vector3 origin, Vector3 dir, out RaycastHit hitInfo, float distance, int mask, bool isInsideAttack)
        {
            // ... (код без изменений API Godot)
            Ray ray = new Ray(origin, dir);
            if (!isInsideAttack)
            {
                return Physics.Raycast(ray, out hitInfo, distance, mask);
            }
            int num = Physics.RaycastNonAlloc(ray.GetPoint(distance), -dir, raycastResults, distance, mask);
            if (num == 0)
            {
                hitInfo = new RaycastHit();
                return false;
            }
            RaycastHit hit = raycastResults[0];
            for (int i = 0; i < num; i++)
            {
                RaycastHit hit2 = raycastResults[i];
                if (hit2.distance > hit.distance)
                {
                    hit = hit2;
                }
            }
            hitInfo = hit;
            return true;
        }

        // Изменено: Spatial -> Node3D
        private static bool IsInExclusion(Node3D go, Node3D[] exclusions)
        {
            for (int i = 0; i < exclusions.Count<Node3D>(); i++)
            {
                if (go.Equals(exclusions[i]))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsValidFloat(float val) =>
            !(float.IsInfinity(val) || float.IsNaN(val));

        // Изменено: Quat -> Quaternion, .w, .x, .y, .z -> .W, .X, .Y, .Z
        public static bool IsValidQuaternion(Godot.Quaternion rot) =>
            (IsValidFloat(rot.W) && (IsValidFloat(rot.X) && IsValidFloat(rot.Y))) && IsValidFloat(rot.Z);

        // Изменено: .x, .y, .z -> .X, .Y, .Z
        public static bool IsValidVector3(Vector3 v) =>
            (IsValidFloat(v.X) && IsValidFloat(v.Y)) && IsValidFloat(v.Z);


        
        /// ///////////////////////////
        /// ///////////////////////////

        // Изменено: Spatial[] -> Node3D[]
        public static bool RaycastWithExclusion(Vector3 origin, Vector3 dir, out RaycastHit hitInfo, float distance, int mask, Node3D[] exclusions)
        {
            if (exclusions == null)
            {
                return Physics.Raycast(origin, dir, out hitInfo, distance, mask);
            }
            int num = Physics.RaycastNonAlloc(origin, dir, raycastResults, distance, mask);
            for (int i = 0; i < num; i++)
            {
                RaycastHit hit = raycastResults[i];
                // Изменено: Spatial -> Node3D (и предполагаем, что hit.collider это Node3D)
                Node3D gameObject = hit.collider as Node3D; 
                if ((gameObject != null) && !IsInExclusion(gameObject, exclusions))
                {
                    hitInfo = hit;
                    return true;
                }
            }
            hitInfo = new RaycastHit();
            return false;
        }

        public static void SetAngularVelocitySafe(this ProxyRigidbody rigidbody, Vector3 angularVelocity)
        {
            if (!IsValidVector3(angularVelocity))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set angularVelocity. StackTrace:[{0}]", Environment.StackTrace);
            }
            else
            {
                rigidbody.AngularVelocity = angularVelocity;
            }
        }

        // Изменено: Spatial -> Node3D
        public static void SetLocalEulerAnglesSafe(this Node3D transform, Vector3 localEulerAngles)
        {
            if (!IsValidVector3(localEulerAngles))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set localEulerAngles. transform: {0}, localEulerAngles: {1} StackTrace:[{2}]", transform, localEulerAngles, Environment.StackTrace);
            }
            else
            {
                transform.RotationDegrees = localEulerAngles;
            }
        }

        // Изменено: Spatial -> Node3D
        public static void SetLocalPositionSafe(this Node3D transform, Vector3 localPosition)
        {
            if (!IsValidVector3(localPosition))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set localPosition. transform: {0}, localPosition: {1} StackTrace:[{2}]", transform, localPosition, Environment.StackTrace);
            }
            else
            {
                transform.Position = localPosition;
            }
        }

        // Изменено: Spatial -> Node3D, Quat -> Quaternion
        public static void SetLocalRotationSafe(this Node3D transform, Godot.Quaternion localRotation)
        {
            if (!IsValidQuaternion(localRotation))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set localRotation. transform: {0}, orientation: {1} StackTrace:[{2}]", transform, localRotation, Environment.StackTrace);
            }
            else
            {
                // Изменено: Установка через Quaternion
                transform.Quaternion = localRotation;
            }
        }

        // Изменено: Spatial -> Node3D
        public static void SetPositionSafe(this Node3D transform, Vector3 position)
        {
            if (!IsValidVector3(position))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set position. transform: {0}, position: {1} StackTrace:[{2}]", transform, position, Environment.StackTrace);
            }
            else
            {
                transform.GlobalPosition = position;
            }
        }

        // Изменено: Spatial -> Node3D, Quat -> Quaternion
        public static void SetRotationSafe(this Node3D transform, Godot.Quaternion rotation)
        {
            if (!IsValidQuaternion(rotation))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set rotation. transform: {0}, orientation: {1} StackTrace:[{2}]", transform, rotation, Environment.StackTrace);
            }
            else
            {
                // Изменено: Установка GlobalRotation через Euler (как было), но из Quaternion
                transform.GlobalRotation = rotation.GetEuler();
            }
        }

        public static void SetVelocitySafe(this ProxyRigidbody rigidbody, Vector3 velocity)
        {
            if (!IsValidVector3(velocity))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid set velocity. StackTrace:[{0}]", Environment.StackTrace);
            }
            else
            {
                rigidbody.LinearVelocity = velocity;
            }
        }

        public static bool ValidateMovement(Movement m)
        {
            // ... (логика без изменений API, т.к. Movement.cs будет обновлен)
            if (!IsValidQuaternion(m.Orientation))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid movement orientation. Movement={0} StackTrace:[{1}]", m, Environment.StackTrace);
                return false;
            }
            if (!IsValidVector3(m.Position))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid movement position. Movement={0} StackTrace:[{1}]", m, Environment.StackTrace);
                return false;
            }
            if (!IsValidVector3(m.Velocity))
            {
                //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid movement velocity. Movement={0} StackTrace:[{1}]", m, Environment.StackTrace);
                return false;
            }
            if (IsValidVector3(m.AngularVelocity))
            {
                return true;
            }
            //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid movement angularVelocity. Movement={0} StackTrace:[{1}]", m, Environment.StackTrace);
            return false;
        }

        // Изменено: Quat -> Quaternion
        public static bool ValidateQuaternion(Godot.Quaternion rot)
        {
            if (IsValidQuaternion(rot))
            {
                return true;
            }
            //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid Quaternion: {0} StackTrace:[{1}]", rot, Environment.StackTrace);
            return false;
        }

        public static bool ValidateVector3(Vector3 v)
        {
            if (IsValidVector3(v))
            {
                return true;
            }
            //LoggerProvider.GetLogger(typeof(PhysicsUtil)).WarnFormat("Invalid Vector3: {0} StackTrace:[{1}]", v, Environment.StackTrace);
            return false;
        }
    }
}
