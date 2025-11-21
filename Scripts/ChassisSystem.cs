using SecuredSpace.Important.TPhysics;
using System;
using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using UTanksClient.ECS.Types.Battle;
using SecuredSpace.UnityExtend;
using UnityMockAnalog.Raycast;
using NECS.Core.Logging;
using UnityMockAnalog.Physics;

namespace SecuredSpace.Important.Raven
{
    // Изменено: RigidBody -> RigidBody3D
    public partial class ChassisSystem : RigidBody3D
    {
        // ... (Константы и публичные поля ChassisSystem остаются без изменений) ...
        private const float SELF_TANK_UPDATE_PERIOD = 0f;
        private const float REMOTE_TANK_UPDATE_PERIOD = 0.05f;
        private const float REMOTE_INVISBILE_TANK_UPDATE_PERIOD = 0.1f;
        private const float REMOTE_RANDOM_TANK_UPDATE_PERIOD = 0.05f;
        private static readonly string RIGHT_AXIS = "MoveRight";
        private static readonly string LEFT_AXIS = "MoveLeft";
        private static readonly string FORWARD_AXIS = "MoveForward";
        private static readonly string BACKWARD_AXIS = "MoveBackward";
        private const float MIN_ACCELERATION = 4f;
        private const float SQRT1_2 = 0.7071068f;
        private const float FULL_FORCE_ANGLE = 0.7853982f; //(float)Math.PI / 4f;
        private const float ZERO_FORCE_ANGLE = 1.047198f; //(float)Math.PI / 3f;
        private const float FULL_SLOPE_ANGLE = 0.7853982f; //(float)Math.PI / 4f;
        private const float MAX_SLOPE_ANGLE = 1.047198f; //(float)Math.PI / 3f;
        private static readonly float FULL_SLOPE_COS_ANGLE = Mathf.Cos(0.7853982f); //(float)Math.PI / 4f
        private static readonly float MAX_SLOPE_COS_ANGLE = Mathf.Cos(1.047198f); //(float)Math.PI / 3f
        public TankChassisManager chassisManager;
        public float SpringScaler = 2f;
        public float SpringCoefManual = 0f;
        public float SideDamperScaler = 2f;
        public float InertiaTorqueScaler = 1f;
        //public LogComponent LogComponent;
        public float SideSprindDamperDelta = 0.00003f;
        public float FrontSpringDamperDelta = 0.000007f;
        public float SwingCoef = 1f;

        public Vector3 inertiaVelocity = new Vector3();

        // 'original' значения теперь хранятся в TankChassis
        // private float originalLinearDamp;
        // private float originalAngularDamp;

        // Изменено: Physics.gravity больше не существует. Используем ProjectSettings.
        private Vector3 Gravity => (Vector3)ProjectSettings.GetSetting("physics/3d/default_gravity_vector");

        private void AddSurfaceVelocitiesFromRay(TankChassis chassisData, SuspensionRay ray, Vector3 contactsMidpoint, ref Vector3 surfaceVelocity, ref Vector3 angularSurfaceVelocity)
        {
            //////+++++++++++++++
            if (ray.hasCollision)
            {
                surfaceVelocity += ray.surfaceVelocity;
                Vector3 lhs = ray.rayHit.point - contactsMidpoint;
                if (lhs.LengthSquared() > 0.0001f)
                {
                    angularSurfaceVelocity += lhs.Cross(ray.surfaceVelocity) / lhs.LengthSquared();
                }
            }
        }

        // Подпись изменена, принимает TankChassis
        private void AdjustSuspensionSpringCoeff(TankChassis chassisData)
        {
            //////+++++++++++++++
            ProxyRigidbody rigidbody = chassisData.Rigidbody.Rigidbody;
            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;
            ChassisComponent chassis = chassisData.Chassis;

            // Изменено: Physics.gravity
            float num = Gravity.Length() * rigidbody.Mass;
            chassis.SpringCoeff = num / ((SpringScaler * chassisConfig.NumRaysPerTrack) * (chassisConfig.MaxRayLength - chassisConfig.NominalRayLength));
            if (SpringCoefManual != 0f)
                chassis.SpringCoeff = SpringCoefManual;
        }

        private void ApplyForceFromRay(SuspensionRay ray, ProxyRigidbody rigidbody, Vector3 bodyForwardAxis, float forcePerRay)
        {
            if (ray.hasCollision)
            {
                float angle = Mathf.Abs(Mathf.Acos(ray.rayHit.normal.Normalized().Y)); // Изменено: .y -> .Y
                if (angle < ZERO_FORCE_ANGLE)
                {
                    float calculatedForce = forcePerRay;
                    if (angle > FULL_FORCE_ANGLE)
                        calculatedForce *= (ZERO_FORCE_ANGLE - angle) / (ZERO_FORCE_ANGLE - FULL_FORCE_ANGLE);
                    
                    // Изменено: .x -> .X, .z -> .Z
                    Vector3 force = bodyForwardAxis * calculatedForce * (Mathf.Abs(rigidbody.LinearVelocity.X) > 0.5 || Mathf.Abs(rigidbody.LinearVelocity.Z) > 0.5f ? SwingCoef : 1);
                    rigidbody.AddForceAtPositionSafe(force, ray.GetGlobalOrigin());
                }
                // float num = Mathf.Abs(Mathf.Acos(ray.rayHit.normal.Normalized().y));
                // if (num < 1.047198f)
                // {
                //     float num2 = forcePerRay;
                //     if (num > 1.047198f)
                //     {
                //         num2 *= (1.047198f - num) / 0.2617994f;
                //     }
                //     Vector3 force = bodyForwardAxis * num2 * (1 * (Math.Abs(rigidbody.LinearVelocity.x) > 0.5 || Math.Abs(rigidbody.LinearVelocity.z) > 0.5f ? SwingCoef : 1));
                //     rigidbody.AddForceAtPositionSafe(force, ray.GetGlobalOrigin());
                // }
            }
        }

        // Подпись изменена, принимает TankChassis
        private void ApplyMovementForces(TankChassis chassisData, float dt)
        {
            TrackComponent track = chassisData.Track;
            if ((track.LeftTrack.numContacts + track.RightTrack.numContacts) > 0)
            {
                CalculateNetSurfaceVelocities(chassisData, out Vector3 surfaceVelocity, out Vector3 angularSurfaceVelocity);
            
                // Изменено: .basis.y.y -> .Basis.Y.Y
                float slopeCoeff = CalculateSlopeCoefficient(chassisData.Rigidbody.Rigidbody.GlobalTransform.Basis.Y.Y);
                
                var calculatedVelocity = CalculateRigidBodyVelocity(chassisData.Rigidbody.Rigidbody, surfaceVelocity, (chassisData.SpeedConfig.SideAcceleration * slopeCoeff) * dt, out float forwardRelativeSpeed);
                chassisData.Rigidbody.Rigidbody.LinearVelocity = calculatedVelocity;
                
                CalculateSpringInertia(chassisData.Rigidbody.Rigidbody, chassisData);

                if ((track.LeftTrack.numContacts > 0) || (track.RightTrack.numContacts > 0))
                {
                    Vector3 relativeAngularVelocity = CalculateRelativeAngularVelocity(chassisData, dt, slopeCoeff * 1.2f, angularSurfaceVelocity, forwardRelativeSpeed);
                    chassisData.Rigidbody.Rigidbody.AngularVelocity = angularSurfaceVelocity + relativeAngularVelocity;
                }
                // Vector3 vector;
                // Vector3 vector2;
                // float num2;
                // ProxyRigidbody rigidbody = node.rigidbody.Rigidbody;
                // ChassisConfigComponent chassisConfig = node.chassisConfig;
                // this.CalculateNetSurfaceVelocities(node, out vector, out vector2);
                // //LogComponent.Write("CalculateNetSurfaceVelocities", new LogObj { Vector3 = vector });
                // float num = this.CalculateSlopeCoefficient(rigidbody.GlobalTransformP.basis.y.y);
                // var calculatedVelocity = this.CalculateRigidBodyVelocity(rigidbody, vector, (node.speedConfig.SideAcceleration * num) * dt, out num2);
                // rigidbody.SetVelocitySafe(calculatedVelocity);
                // this.CalculateSpringInertia(rigidbody, node, calculatedVelocity);
                // if ((track.LeftTrack.numContacts > 0) || (track.RightTrack.numContacts > 0))
                // {
                //     Vector3 vector4 = this.CalculateRelativeAngularVelocity(node, dt, num * 1.2f, vector2, num2);
                //     Vector3 normalized = rigidbody.GlobalTransformP.basis.XformInv(rigidbody.AngularVelocity).Normalized();//transform.InverseTransformDirection
                //     if ((Mathf.Abs(node.chassis.TurnAxis) > 0f) && (Mathf.Sign(normalized.y) != Mathf.Sign(node.chassis.TurnAxis)))
                //     {
                //         float y = Mathf.Lerp(0f, normalized.y, (0.2f * dt) * 60f);
                //         vector2 -= rigidbody.GlobalTransformP.basis.Xform(new Vector3(0f, y, 0f));//transform.TransformDirection
                //     }
                //     rigidbody.SetAngularVelocitySafe(vector2 + vector4);
                // }
            }
        }

        // Подпись изменена, принимает TankChassis
        public void ApplyStaticFriction(TankChassis chassisData)
        {
            TrackComponent tracks = chassisData.Track;
            ProxyRigidbody rigidbody = chassisData.Rigidbody.Rigidbody;

            bool hasGoodContact = (tracks.RightTrack.numContacts >= (tracks.RightTrack.rays.Length >> 1)) || (tracks.LeftTrack.numContacts >= (tracks.LeftTrack.rays.Length >> 1));

            if (hasGoodContact)
            {
                // Изменено: .basis.y -> .Basis.Y
                Vector3 up = rigidbody.GlobalTransform.Basis.Y;
                // Изменено: Physics.gravity
                float gravityDotUp = Gravity.Dot(up);
                float slopeLimit = SQRT1_2 * Gravity.Length(); 

                if (Mathf.Abs(gravityDotUp) > slopeLimit)
                {
                    // Изменено: Physics.gravity
                    Vector3 counterGravityForce = (up * gravityDotUp - Gravity) * rigidbody.Mass;
                    // Изменено: AddCentralForce -> ApplyCentralForce
                    rigidbody.AddCentralForce(counterGravityForce);
                }
            }

            // if ((tracks.RightTrack.numContacts >= (tracks.RightTrack.rays.Length >> 1)) || (tracks.LeftTrack.numContacts >= (tracks.LeftTrack.rays.Length >> 1)))
            // {
            //     Vector3 up = rigidbody.GlobalTransformP.basis.y;
            //     float num = Vector3U.Dot(Physics.gravity, up);
            //     float num2 = 0.7071068f * Vector3U.Magnitude(Physics.gravity);
            //     if ((num < -num2) || (num > num2))
            //     {
            //         Vector3 force = ((up * num) - Physics.gravity) * rigidbody.Mass;
            //         rigidbody.AddForceSafe(force);
            //     }
            // }
        }

        // Подпись изменена, принимает TankChassis
        private float CalculateForcePerRay(TankChassis chassisData, float dt, float forwardRelativeSpeed)
        {
            // ... (логика без изменений API)
            float acceleration;
            float deltaV;

            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;
            ChassisComponent chassis = chassisData.Chassis;
            TrackComponent track = chassisData.Track;

            if (chassis.EffectiveMoveAxis == 0f)
            {
                deltaV = -Mathf.Sign(forwardRelativeSpeed) * chassisData.Speed.Acceleration * dt;
                if (Mathf.Sign(forwardRelativeSpeed) != Mathf.Sign(forwardRelativeSpeed + deltaV))
                    deltaV = -forwardRelativeSpeed;
            }
            else
            {
                acceleration = IsReversedMove(chassis.EffectiveMoveAxis, forwardRelativeSpeed) ? chassisData.SpeedConfig.ReverseAcceleration : chassisData.Speed.Acceleration;
                deltaV = chassis.EffectiveMoveAxis * acceleration * dt;
            }

            float newSpeed = Mathf.Clamp(forwardRelativeSpeed + deltaV, -chassisData.EffectiveSpeed.MaxSpeed, chassisData.EffectiveSpeed.MaxSpeed);
            float finalDeltaV = newSpeed - forwardRelativeSpeed;

            if (chassisData.EffectiveSpeed.MaxSpeed > 0)
            {
                float traction = 1f - Mathf.Abs(forwardRelativeSpeed / chassisData.EffectiveSpeed.MaxSpeed);
                if (traction < 1f && (chassis.EffectiveMoveAxis * Mathf.Sign(forwardRelativeSpeed) > 0f))
                    finalDeltaV *= traction;
            }

            float requiredAcceleration = finalDeltaV / dt;
            if (Mathf.Abs(requiredAcceleration) < MIN_ACCELERATION && Mathf.Abs(newSpeed) > 0.5f * chassisData.EffectiveSpeed.MaxSpeed)
                requiredAcceleration = Mathf.Sign(requiredAcceleration) * MIN_ACCELERATION;

            int totalRays = 2 * chassisConfig.NumRaysPerTrack;
            int contactingRays = track.LeftTrack.numContacts + track.RightTrack.numContacts;
            float force = (requiredAcceleration * chassisData.Rigidbody.Rigidbody.Mass) * (contactingRays + (0.42f * (totalRays - track.LeftTrack.numContacts))) / totalRays;
            
            return contactingRays > 0 ? force / contactingRays : force / totalRays;

            // ChassisConfigComponent chassisConfig = node.chassisConfig;
            // ChassisComponent chassis = node.chassis;
            // float maxSpeed = node.effectiveSpeed.MaxSpeed;
            // TrackComponent track = node.track;
            // ProxyRigidbody rigidbody = node.rigidbody.Rigidbody;
            // float acceleration = node.speed.Acceleration;
            // float num3 = 0f;
            // if (chassis.EffectiveMoveAxis == 0f)
            // {
            //     num3 = (-MathUtil.Sign(forwardRelativeSpeed) * acceleration) * dt;
            //     if (MathUtil.Sign(forwardRelativeSpeed) != MathUtil.Sign(forwardRelativeSpeed + num3))
            //     {
            //         num3 = -forwardRelativeSpeed;
            //     }
            // }
            // else
            // {
            //     if (this.IsReversedMove(chassis.EffectiveMoveAxis, forwardRelativeSpeed))
            //     {
            //         acceleration = node.speedConfig.ReverseAcceleration;
            //     }
            //     num3 = (chassis.EffectiveMoveAxis * acceleration) * dt;
            // }
            // float f = Mathf.Clamp(forwardRelativeSpeed + num3, -maxSpeed, maxSpeed);
            // float num5 = f - forwardRelativeSpeed;
            // float num6 = 1f;
            // float num7 = (maxSpeed <= 0f) ? num6 : UnityMockAnalog.Mathf.Clamp01(1f - Mathf.Abs((float)(forwardRelativeSpeed / maxSpeed)));
            // if ((num7 < num6) && ((chassis.EffectiveMoveAxis * MathUtil.Sign(forwardRelativeSpeed)) > 0f))
            // {
            //     num5 *= num7 / num6;
            // }
            // float num8 = num5 / dt;
            // if ((Mathf.Abs(num8) < 4f) && (Mathf.Abs(f) > (0.5f * maxSpeed)))
            // {
            //     num8 = MathUtil.SignEpsilon(num8, 0.1f) * 4f;
            // }
            // int num10 = track.LeftTrack.numContacts + track.RightTrack.numContacts;
            // int num11 = 2 * chassisConfig.NumRaysPerTrack;
            // float num12 = ((num8 * rigidbody.Mass) * (num10 + (0.42f * (num11 - track.LeftTrack.numContacts)))) / ((float)num11);
            // return ((num10 <= 0) ? num12 : (num12 / ((float)num10)));
        }

        // Подпись изменена, принимает TankChassis
        private void CalculateNetSurfaceVelocities(TankChassis chassisData, out Vector3 surfaceVelocity, out Vector3 angularSurfaceVelocity)
        {
            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;
            TrackComponent track = chassisData.Track;

            Vector3 contactsMidpoint = GetContactsMidpoint(chassisData);
            surfaceVelocity = Vector3.Zero;
            angularSurfaceVelocity = Vector3.Zero;

            for (int i = 0; i < chassisData.ChassisConfig.NumRaysPerTrack; i++)
            {
                AddSurfaceVelocitiesFromRay(chassisData, track.LeftTrack.rays[i], contactsMidpoint, ref surfaceVelocity, ref angularSurfaceVelocity);
                AddSurfaceVelocitiesFromRay(chassisData, track.RightTrack.rays[i], contactsMidpoint, ref surfaceVelocity, ref angularSurfaceVelocity);
            }

            float totalContacts = track.LeftTrack.numContacts + track.RightTrack.numContacts;
            if (totalContacts > 0)
            {
                surfaceVelocity /= totalContacts;
                angularSurfaceVelocity /= totalContacts;
            }

            // ChassisConfigComponent chassisConfig = node.chassisConfig;
            // TrackComponent track = node.track;
            // Vector3 contactsMidpoint = this.GetContactsMidpoint(chassisConfig, track);
            // surfaceVelocity = Vector3.Zero;
            // angularSurfaceVelocity = Vector3.Zero;
            // for (int i = 0; i < chassisConfig.NumRaysPerTrack; i++)
            // {
            //     this.AddSurfaceVelocitiesFromRay(node, track.LeftTrack.rays[i], contactsMidpoint, ref surfaceVelocity, ref angularSurfaceVelocity);
            //     this.AddSurfaceVelocitiesFromRay(node, track.RightTrack.rays[i], contactsMidpoint, ref surfaceVelocity, ref angularSurfaceVelocity);
            // }
            // float num2 = track.LeftTrack.numContacts + track.RightTrack.numContacts;
            // surfaceVelocity = (num2 <= 0f) ? surfaceVelocity : (surfaceVelocity / num2);
            // angularSurfaceVelocity = (num2 <= 0f) ? angularSurfaceVelocity : (angularSurfaceVelocity / num2);
        }

        // Подпись изменена, принимает TankChassis
        private Vector3 CalculateRelativeAngularVelocity(TankChassis chassisData, float dt, float slopeCoeff, Vector3 surfaceAngularVelocity, float forwardRelativeSpeed)
        {
            ProxyRigidbody rigidbody = chassisData.Rigidbody.Rigidbody;

            // Изменено: .basis.y -> .Basis.Y, .basis.z -> .Basis.Z
            Vector3 up = rigidbody.GlobalTransform.Basis.Y;
            Vector3 forward = -rigidbody.GlobalTransform.Basis.Z; // Godot's forward
            Vector3 currentRelativeAngularVel = rigidbody.AngularVelocity - surfaceAngularVelocity;

            TrackComponent track = chassisData.Track;
            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;
            
            float relativeTurnSpeed = currentRelativeAngularVel.Dot(up);
            
            float forcePerRay = CalculateForcePerRay(chassisData, dt, forwardRelativeSpeed);
            for (int i = 0; i < chassisConfig.NumRaysPerTrack; i++)
            {
                ApplyForceFromRay(track.LeftTrack.rays[i], chassisData.Rigidbody.Rigidbody, forward, forcePerRay);
                ApplyForceFromRay(track.RightTrack.rays[i], chassisData.Rigidbody.Rigidbody, forward, forcePerRay);
            }
            
            float currentDot = currentRelativeAngularVel.Dot(up);
            float newRelativeTurnSpeed = RecalculateRelativeTurnSpeed(chassisData, dt, relativeTurnSpeed, slopeCoeff);

            return currentRelativeAngularVel + (newRelativeTurnSpeed - currentDot) * up;
            
            // ChassisConfigComponent chassisConfig = node.chassisConfig;
            // TrackComponent track = node.track;
            // ProxyRigidbody rigidbody = node.rigidbody.Rigidbody;
            // float maxTurnSpeed = node.effectiveSpeed.MaxTurnSpeed * 0.01745329f;
            // Vector3 up = rigidbody.GlobalTransformP.basis.y;
            // Vector3 forward = rigidbody.GlobalTransformP.basis.z;
            // Vector3 lhs = rigidbody.AngularVelocity - surfaceAngularVelocity;
            // float relativeTurnSpeed = Vector3U.Dot(lhs, up);
            // float forcePerRay = this.CalculateForcePerRay(node, dt, forwardRelativeSpeed);
            // for (int i = 0; i < chassisConfig.NumRaysPerTrack; i++)
            // {
            //     this.ApplyForceFromRay(track.LeftTrack.rays[i], rigidbody, forward, forcePerRay);
            //     this.ApplyForceFromRay(track.RightTrack.rays[i], rigidbody, forward, forcePerRay);
            // }
            // float num5 = Vector3U.Dot(lhs, up);
            // return (lhs + ((this.RecalculateRelativeTurnSpeed(node, dt, maxTurnSpeed, relativeTurnSpeed, slopeCoeff) - num5) * up));
        }

        private Vector3 CalculateRigidBodyVelocity(ProxyRigidbody rigidbody, Vector3 surfaceVelocity, float sideSpeedDelta, out float forwardRelativeSpeed)
        {
            // Изменено: .basis.x -> .Basis.X, .basis.z -> .Basis.Z
            Vector3 right = rigidbody.GlobalTransform.Basis.X;
            Vector3 forward = -rigidbody.GlobalTransform.Basis.Z; // Godot's forward
            Vector3 relativeVelocity = rigidbody.LinearVelocity - surfaceVelocity;
            
            forwardRelativeSpeed = relativeVelocity.Dot(forward);
            
            relativeVelocity += CalculateSideVelocityDelta(relativeVelocity, right, sideSpeedDelta) * right;
            return (surfaceVelocity + relativeVelocity);

            // Vector3 right = rigidbody.GlobalTransformP.basis.x;
            // Vector3 lhs = rigidbody.LinearVelocity - surfaceVelocity;
            
            // forwardRelativeSpeed = Vector3U.Dot(lhs, rigidbody.GlobalTransformP.basis.z);
            
            // lhs += this.CalculateSideVelocityDelta(lhs, right, sideSpeedDelta) * right;
            
            // return (surfaceVelocity + lhs);
        }

        // Подпись изменена
        private void CalculateMoveInertia(ProxyRigidbody rigidbody, TankChassis chassisData, Vector3 velocity)
        {
            float moveInertiaCoef = 0.1f;
            float t = rigidbody.Mass / 1000 * TimeService.fixedDeltaTime * moveInertiaCoef;
            // Изменено: .x -> .X, .y -> .Y, .z -> .Z
            rigidbody.LinearVelocity = new Vector3(Mathf.Lerp(inertiaVelocity.X, rigidbody.LinearVelocity.X, t), rigidbody.LinearVelocity.Y, Mathf.Lerp(inertiaVelocity.Z, rigidbody.LinearVelocity.Z, t));
        }

        // Подпись изменена
        private void CalculateSpringInertia(ProxyRigidbody rigidbody, TankChassis chassisData)
        {
            if (rigidbody.LinearVelocity.LengthSquared() < 0.1f) return;

            float moveAngle = RigidbodyDirtyMoveAngle(rigidbody);
            // Изменено: .y -> .Y
            float tankAngle = rigidbody.RotationDegrees.Y;
            float angleDiff = DegreeDistinct(tankAngle, moveAngle);

            float rightPercentage = 0f;
            if (angleDiff >= 0 && angleDiff <= 180) rightPercentage = angleDiff / 180f;
            else rightPercentage = -(360f - angleDiff) / 180f;

            float contactFactor = (float)(chassisData.Track.LeftTrack.numContacts + chassisData.Track.RightTrack.numContacts) / (chassisData.ChassisConfig.NumRaysPerTrack * 2f);

            // Apply torque around the tank's forward axis
            // Изменено: .basis.z -> .Basis.Z
            Vector3 forward = -rigidbody.GlobalTransform.Basis.Z;
            rigidbody.AngularVelocity += forward * rightPercentage * rigidbody.LinearVelocity.Length() * rigidbody.Mass * SideSprindDamperDelta * contactFactor;

            // var rigidEuler = rigidbody.RotationDegreesP;
            // var NullRotateVelocity = new Quat(new Vector3((rigidEuler.x >= 0 ? 360 - rigidEuler.x : 360 + rigidEuler.x), (rigidEuler.y >= 0 ? 360 - rigidEuler.y : 360 + rigidEuler.y), (rigidEuler.z >= 0 ? 360 - rigidEuler.z : 360 + rigidEuler.z))).Multiply(velocity);
            // var MoveAngle = DegreeDistinct(rigidbody.RotationDegreesP.y, RigidbodyDirtyMoveAngle(rigidbody));
            // float rightPercentage = 0f;
            // float forwardPercentage = 0f;

            // if (MoveAngle >= 0 && MoveAngle <= 90)
            // {
            //     rightPercentage = (((MoveAngle)) / 90);
            //     forwardPercentage = (1 - ((MoveAngle)) / 90) * -1;
            // }
            // else if (MoveAngle > 90 && MoveAngle <= 180)
            // {
            //     rightPercentage = (1 - (MoveAngle - 90) / 90);
            //     forwardPercentage = ((MoveAngle - 90) / 90);

            // }
            // else if (MoveAngle > 180 && MoveAngle <= 270)
            // {

            //     rightPercentage = (MoveAngle - 180) / 90 * -1;
            //     forwardPercentage = 1 - (MoveAngle - 180) / 90;
            // }
            // else if (MoveAngle > 270 && MoveAngle <= 360)
            // {
            //     rightPercentage = (1 - (MoveAngle - 270) / 90) * -1;
            //     forwardPercentage = ((MoveAngle - 270) / 90) * -1;
            // }

            // rigidbody.AngularVelocity = rigidbody.GlobalTransformP.basis.z * rightPercentage * Vector3U.Magnitude(rigidbody.LinearVelocity) * rigidbody.Mass * SideSprindDamperDelta * ((float)(node.track.LeftTrack.numContacts + node.track.RightTrack.numContacts) / (node.chassisConfig.NumRaysPerTrack * 2f)) + rigidbody.AngularVelocity;
        }

        private float RigidbodyDirtyMoveAngle(ProxyRigidbody rigidbody)
        {
            // Изменено: .z -> .Z, .x -> .X
            if (Mathf.Abs(rigidbody.LinearVelocity.Z) < 0.01f && Mathf.Abs(rigidbody.LinearVelocity.X) < 0.01f) return 0f;
            return (Mathf.Atan2(rigidbody.LinearVelocity.X, rigidbody.LinearVelocity.Z) * NECS.MathEx.Rad2Deg + 360f) % 360f;

            // if (rigidbody.LinearVelocity.z >= 0)
            // {
            //     if (rigidbody.LinearVelocity.x >= 0)
            //         return (float)Math.Atan(Math.Abs(rigidbody.LinearVelocity.x) / Math.Abs(rigidbody.LinearVelocity.z)) * UnityMockAnalog.Mathf.Rad2Deg;
            //     else
            //         return 270 + (float)Math.Atan(Math.Abs(rigidbody.LinearVelocity.z) / Math.Abs(rigidbody.LinearVelocity.x)) * UnityMockAnalog.Mathf.Rad2Deg;
            // }
            // else
            // {
            //     if (rigidbody.LinearVelocity.x >= 0)
            //         return 90 + (float)Math.Atan(Math.Abs(rigidbody.LinearVelocity.z) / Math.Abs(rigidbody.LinearVelocity.x)) * UnityMockAnalog.Mathf.Rad2Deg;
            //     else
            //         return 180 + (float)Math.Atan(Math.Abs(rigidbody.LinearVelocity.x) / Math.Abs(rigidbody.LinearVelocity.z)) * UnityMockAnalog.Mathf.Rad2Deg;
            // }
        }

        private float DegreeDistinct(float AngleA, float AngleB)
        {
            return (AngleA - AngleB + 360f) % 360f;

            // if (AngleA < AngleB)
            // {
            //     return 360 - (AngleB - AngleA);
            // }
            // else
            // {
            //     return (AngleA - AngleB);
            // }
            // return 0f;
        }

        private float CalculateSideVelocityDelta(Vector3 relativeVelocity, Vector3 xAxis, float sideSpeedDelta)
        {
            float currentSideSpeed = relativeVelocity.Dot(xAxis);
            float newSideSpeed = currentSideSpeed;

            if (newSideSpeed < 0f) newSideSpeed = Mathf.Min(0f, newSideSpeed + sideSpeedDelta);
            else if (newSideSpeed > 0f) newSideSpeed = Mathf.Max(0f, newSideSpeed - sideSpeedDelta);

            return newSideSpeed - currentSideSpeed;
            
            // float num = Vector3U.Dot(relativeVelocity, xAxis);
            // float num2 = num;
            // if (num2 < 0f)
            // {
            //     num2 = (sideSpeedDelta <= -num2) ? (num2 + sideSpeedDelta) : 0f;
            // }
            // else if (num2 > 0f)
            // {
            //     num2 = (sideSpeedDelta <= num2) ? (num2 - sideSpeedDelta) : 0f;
            // }
            // return (num2 - num);
        }

        private float CalculateSlopeCoefficient(float upAxisY)
        {
            //////+++++++++++++++
            
            if (upAxisY < FULL_SLOPE_COS_ANGLE)
            {
                if (upAxisY < MAX_SLOPE_COS_ANGLE) return 0f;
                return (upAxisY - MAX_SLOPE_COS_ANGLE) / (FULL_SLOPE_COS_ANGLE - MAX_SLOPE_COS_ANGLE);
            }
            return 1f;

            // float num = 1f;
            // if (upAxisY < FULL_SLOPE_COS_ANGLE)
            // {
            //     num = (upAxisY >= MAX_SLOPE_COS_ANGLE) ? ((1.047198f - Mathf.Acos(upAxisY)) / 0.2617994f) : 0f;
            // }
            // return num;
        }

        private float CalculateTurnCoefficient(TrackComponent trackComponent)
        {
            //////+++++++++++++++
            float num = 1f;
            if ((trackComponent.LeftTrack.numContacts == 0) || (trackComponent.RightTrack.numContacts == 0))
            {
                num = 0.5f;
            }
            return num;
        }

        // Подпись изменена, логика перенесена в InitTankChassis
        private void CreateTracks(TankChassis chassisData)
        {
            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;
            ProxyRigidbody rigidbody = chassisData.Rigidbody.Rigidbody;
            // Изменено: CollisionShape -> CollisionShape3D
            CollisionShape3D boundsCollider = chassisData.TankColliders.BoundsCollider;            
            ChassisComponent chassis = chassisData.Chassis; // Шасси уже должно быть создано

            // Изменено: ConvexPolygonShape -> ConvexPolygonShape3D
            // Изменено: .Size() -> .GetAabb().Size (Предполагая, что нам нужен размер AABB)
            // ВНИМАНИЕ: .Size() не является стандартным методом. Если это был BoxShape, используйте (boundsCollider.Shape as BoxShape3D).Size
            // Судя по коду ниже, размер задан вручную, поэтому `sizeColld` не используется.
            // var sizeColld = (boundsCollider.Shape as ConvexPolygonShape3D).GetAabb().Size; // Пример
            
            var sizeColld = (boundsCollider.Shape as ConvexPolygonShape3D).Size();

            Vector3 sizeCollsize = sizeColld.size;//new Vector3(2.31f, 1.0395f, 3.667793f);
            Vector3 sizeCollcenter = sizeColld.center ;//new Vector3(2.384186E-07f, 0.51975f, 0.01410294f);

            // Изменено: .z -> .Z, .x -> .X, .y -> .Y
            float trackLength = sizeCollsize.Z * 0.8f;
            float num2 = sizeCollsize.X - chassisConfig.TrackSeparation;
            Vector3 vector3 = sizeCollcenter - new Vector3(0f, sizeCollsize.Y / 2f, 0f);
            Vector3 trackCenterPosition = vector3 + new Vector3(-0.5f * num2, chassisConfig.NominalRayLength, 0f);
            Vector3 vector6 = vector3 + new Vector3(0.5f * num2, chassisConfig.NominalRayLength, 0f);
            float damping = chassisData.Damping.Damping;
            
            TrackComponent component = new TrackComponent
            {
                LeftTrack = new Track(rigidbody, chassisConfig.NumRaysPerTrack, trackCenterPosition, trackLength, chassisConfig, chassis, -1, damping),
                RightTrack = new Track(rigidbody, chassisConfig.NumRaysPerTrack, vector6, trackLength, chassisConfig, chassis, 1, damping)
            };
            
            component.LeftTrack.SetRaycastLayerMask(chassisConfig.trackLayerMask);
            component.RightTrack.SetRaycastLayerMask(chassisConfig.trackLayerMask);
            
            // Вместо AddComponent сохраняем в наш главный объект
            chassisData.Track = component;
        }

        // Подпись изменена, принимает TankChassis
        public void FixedUpdate(TankChassis chassisData, float delta, bool TankMovable)
        {
            bool inputEnabled = true;
            if (TankMovable)
            {
                this.UpdateSelfInput(chassisData, inputEnabled, chassisData.Settings.MovementControlsInverted);
            }

            if (chassisData.TankJump != null && chassisData.TankJump.isNearBegin())
            {
                return;
            }

            ChassisSmootherComponent chassisSmoother = chassisData.ChassisSmoother;
            chassisSmoother.maxSpeedSmoother.SetTargetValue(chassisData.Speed.Speed);
            chassisData.EffectiveSpeed.MaxSpeed = chassisSmoother.maxSpeedSmoother.Update(delta);

            chassisSmoother.maxTurnSpeedSmoother.SetTargetValue(chassisData.Speed.TurnSpeed);
            chassisData.EffectiveSpeed.MaxTurnSpeed = chassisSmoother.maxTurnSpeedSmoother.Update(delta);

            LimitMaxSpeed(chassisData);
            AdjustSuspensionSpringCoeff(chassisData);

            float updatePeriod = 0f;
            //TODO: Проверить логику для remote-танков, если она нужна
            // if (chassisData.CameraVisibleTrigger != null)
            // {
            //     updatePeriod = chassisData.cameraVisibleTrigger.IsVisibleCamera ? 0.05f : 0.1f;
            //     updatePeriod += Const.random * 0.05f;
            // }

            if (UpdateSuspensionContacts(chassisData, delta, updatePeriod) && chassisData.TankJump != null)
            {
                chassisData.TankJump.FinishAndSlowdown();
            }

            ApplyMovementForces(chassisData, delta);
            ApplyStaticFriction(chassisData);

            var contactFactor = (float)(chassisData.Track.LeftTrack.numContacts + chassisData.Track.RightTrack.numContacts) / (chassisData.ChassisConfig.NumRaysPerTrack * 2f);
            chassisData.Rigidbody.Rigidbody.LinearDamp = chassisData.OriginalLinearDamp * contactFactor;
            chassisData.Rigidbody.Rigidbody.AngularDamp = chassisData.OriginalAngularDamp * contactFactor;

            //             if (!(tankJump != null) || !tankJump.isNearBegin())
//             {
//                 bool inputEnabled = true;
//                 if (TankMovable)
//                 {
//                     this.UpdateSelfInput(ref chassisNode, inputEnabled, gameTankSettings.MovementControlsInverted);
//                 }
//                 this.UpdateInput(chassisNode, inputEnabled);
// #if UNITY
//                 this.UpdateTrackMoveAnimation(chassisNode);
// #endif
//                 ChassisSmootherComponent chassisSmoother = chassisNode.chassisSmoother;
//                 chassisSmoother.maxSpeedSmoother.SetTargetValue(chassisNode.speed.TurnSpeed);
//                 float num = chassisSmoother.maxSpeedSmoother.Update(TimeService.fixedDeltaTime);
//                 chassisNode.effectiveSpeed.MaxSpeed = num;
//                 ProxyRigidbody rigidbody = chassisNode.rigidbody.Rigidbody;
//                 if (rigidbody != null)
//                 {
//                     float x = rigidbody.LinearVelocity.x;
//                     float z = rigidbody.LinearVelocity.z;
//                     float t = (!tankJump.OnFly) ? 1f : tankJump.GetSlowdownLerp();
//                     if (((x * x) + (z * z)) > (num * num))
//                     {
//                         float num5 = Mathf.Lerp(1f, num / ((float)Math.Sqrt((double)((x * x) + (z * z)))), t);
//                         Vector3 velocity = new Vector3(rigidbody.LinearVelocity.x * num5, rigidbody.LinearVelocity.y, rigidbody.LinearVelocity.z * num5);
//                         rigidbody.SetVelocitySafe(velocity);
//                     }
//                     chassisSmoother.maxTurnSpeedSmoother.SetTargetValue(chassisNode.speed.TurnSpeed);
//                     chassisNode.effectiveSpeed.MaxTurnSpeed = chassisSmoother.maxTurnSpeedSmoother.Update(TimeService.fixedDeltaTime);
//                     this.AdjustSuspensionSpringCoeff(chassisNode.chassisConfig, chassisNode.chassis, chassisNode.rigidbody.Rigidbody);
//                     float updatePeriod = 0f;
//                     if (!(tankJump != null))
//                     {
//                         updatePeriod = chassisNode.cameraVisibleTrigger.IsVisibleCamera ? 0.05f : 0.1f;
//                         updatePeriod += Const.random * 0.05f;
//                     }
//                     if (this.UpdateSuspensionContacts(chassisNode.track, TimeService.fixedDeltaTime, updatePeriod) && tankJump != null)
//                     {
//                         tankJump.FinishAndSlowdown();
//                     }
//                     this.ApplyMovementForces(chassisNode, TimeService.fixedDeltaTime);
//                     this.ApplyStaticFriction(chassisNode.track, chassisNode.rigidbody.Rigidbody);
//                     var contactFactor = (float)(chassisNode.track.LeftTrack.numContacts + chassisNode.track.RightTrack.numContacts) / (chassisNode.chassisConfig.NumRaysPerTrack * 2f);
//                     rigidbody.LinearDamp = chassisNode.rigidbody.cacheRigidbodyDrag * contactFactor;
//                     rigidbody.AngularDamp = chassisNode.rigidbody.cacheRigidbodyAngularDrag * contactFactor;
//                 }
//             }
        }

        // Подпись изменена
        private void LimitMaxSpeed(TankChassis chassisData)
        {
            float sqrMaxSpeed = chassisData.EffectiveSpeed.MaxSpeed * chassisData.EffectiveSpeed.MaxSpeed;
            ProxyRigidbody rigidbody = chassisData.Rigidbody.Rigidbody;
            TankJumpComponent tankJump = chassisData.TankJump;

            // Изменено: .x -> .X, .z -> .Z
            Vector3 velocity2d = new Vector3(rigidbody.LinearVelocity.X, 0, rigidbody.LinearVelocity.Z);

            if (velocity2d.LengthSquared() > sqrMaxSpeed)
            {
                float t = !tankJump.OnFly ? 1f : tankJump.GetSlowdownLerp();
                float lerpFactor = Mathf.Lerp(1f, chassisData.EffectiveSpeed.MaxSpeed / velocity2d.Length(), t);
                // Изменено: .x -> .X, .y -> .Y, .z -> .Z
                rigidbody.LinearVelocity = new Vector3(rigidbody.LinearVelocity.X * lerpFactor, rigidbody.LinearVelocity.Y, rigidbody.LinearVelocity.Z * lerpFactor);
            }
        }

        public Vector2 TrackTextureOffset = Vector2.Zero;

#if UNITY
        private void UpdateTrackMoveAnimation(TankChassis chassisData)
        {
            if(chassisData.Chassis.EffectiveMoveAxis != 0f)
            {
            }
            if (this.chassisManager.parentHullManager != null)
            {
                chassisManager.parentHullManager.parentTankManager.hullVisualController.MoveAnimation(chassisData.Chassis.EffectiveMoveAxis, 0);
            }
            else //for test purposes
            {
                this.chassisManager.GetComponent<MeshRenderer>().materials[1].SetTextureOffset("_Lightmap", TrackTextureOffset);
                this.chassisManager.GetComponent<MeshRenderer>().materials[1].SetTextureOffset("_Details", TrackTextureOffset);
            }
        }
        #endif

        // Подпись изменена
        private Vector3 GetContactsMidpoint(TankChassis chassisData)
        {
            TrackComponent tracks = chassisData.Track;
            Vector3 midpoint = Vector3.Zero;
            int totalContacts = 0;

            foreach (var ray in tracks.LeftTrack.rays)
            {
                if (ray.hasCollision) { midpoint += ray.rayHit.point; totalContacts++; }
            }
            foreach (var ray in tracks.RightTrack.rays)
            {
                if (ray.hasCollision) { midpoint += ray.rayHit.point; totalContacts++; }
            }

            // Изменено: .origin -> .Origin
            return (totalContacts > 0) ? midpoint / totalContacts : chassisData.Rigidbody.Rigidbody.GlobalTransform.Origin;

            // Vector3 vector = new Vector3();
            // for (int i = 0; i < chassisConfig.NumRaysPerTrack; i++)
            // {
            //     SuspensionRay ray = tracks.LeftTrack.rays[i];
            //     if (ray.hasCollision)
            //     {
            //         vector += ray.rayHit.point;
            //     }
            //     ray = tracks.RightTrack.rays[i];
            //     if (ray.hasCollision)
            //     {
            //         vector += ray.rayHit.point;
            //     }
            // }
            // int num2 = tracks.LeftTrack.numContacts + tracks.RightTrack.numContacts;
            // return ((num2 != 0) ? (vector / ((float)num2)) : Vector3.Zero);
        }

        // Подпись изменена, логика создания компонентов перенесена сюда
        public void InitTankChassis(TankChassis chassisData)
        {
            // 1. Создаем основные компоненты (данные), которые нужны другим
            chassisData.Chassis = new ChassisComponent();
            chassisData.EffectiveSpeed = new EffectiveSpeedComponent();
            
            // 2. Создаем треки
            CreateTracks(chassisData); // Этот метод теперь заполнит chassisData.Track

            // 3. Настраиваем Смуферы
            chassisData.ChassisSmoother.maxSpeedSmoother.Reset(chassisData.Speed.Speed);
            chassisData.ChassisSmoother.maxTurnSpeedSmoother.Reset(chassisData.Speed.TurnSpeed);
            
            // 4. Настраиваем Rigidbody
            chassisData.Rigidbody.Rigidbody.Mass = chassisData.Weight.Weight;
            chassisData.OriginalLinearDamp = chassisData.Rigidbody.Rigidbody.LinearDamp;
            chassisData.OriginalAngularDamp = chassisData.Rigidbody.Rigidbody.AngularDamp;
        }

        private bool IsReversedMove(float moveDirection, float relativeMovementSpeed) =>
            (moveDirection * relativeMovementSpeed) < 0f;

        private bool IsReversedTurn(float turnDirection, float relativeTurnSpeed) =>
            (turnDirection * relativeTurnSpeed) < 0f;

        // Подпись изменена
        private float RecalculateRelativeTurnSpeed(TankChassis chassisData, float dt, float relativeTurnSpeed, float slopeCoeff)
        {
            // ... (логика без изменений API)
            ChassisComponent chassis = chassisData.Chassis;
            ChassisConfigComponent chassisConfig = chassisData.ChassisConfig;

            float maxTurnSpeedRad = UnityMockAnalog.Mathf3.Deg2Rad(chassisData.EffectiveSpeed.MaxTurnSpeed);
            float turnAccelerationRad = UnityMockAnalog.Mathf3.Deg2Rad(chassisData.SpeedConfig.TurnAcceleration);
            
            float turnCoeff = CalculateTurnCoefficient(chassisData.Track);
            float deltaOmega;

            if (chassisData.Chassis.EffectiveTurnAxis == 0f)
            {
                deltaOmega = -Mathf.Sign(relativeTurnSpeed) * turnAccelerationRad * slopeCoeff * dt;
                if (Mathf.Sign(relativeTurnSpeed) != Mathf.Sign(relativeTurnSpeed + deltaOmega))
                    deltaOmega = -relativeTurnSpeed;
            }
            else
            {
                float currentTurnAcceleration = IsReversedTurn(chassisData.Chassis.EffectiveTurnAxis, relativeTurnSpeed)
                    ? UnityMockAnalog.Mathf3.Deg2Rad(chassisData.SpeedConfig.ReverseTurnAcceleration)
                    : turnAccelerationRad;
                
                deltaOmega = chassisData.Chassis.EffectiveTurnAxis * currentTurnAcceleration * slopeCoeff * dt;
                
                if (chassisData.Chassis.EffectiveMoveAxis == -1f && chassisData.ChassisConfig.ReverseBackTurn)
                    deltaOmega = -deltaOmega;
            }

            return Mathf.Clamp(relativeTurnSpeed + deltaOmega, -maxTurnSpeedRad * turnCoeff, maxTurnSpeedRad * turnCoeff);

            // ChassisComponent chassis = node.chassis;
            // ChassisConfigComponent chassisConfig = node.chassisConfig;
            // float num = node.speedConfig.TurnAcceleration * 0.01745329f;
            // float num2 = this.CalculateTurnCoefficient(node.track);
            // float num3 = 0f;
            // if (chassis.EffectiveTurnAxis == 0f)
            // {
            //     num3 = ((-MathUtil.Sign(relativeTurnSpeed) * num) * slopeCoeff) * dt;
            //     if (MathUtil.Sign(relativeTurnSpeed) != MathUtil.Sign(relativeTurnSpeed + num3))
            //     {
            //         num3 = -relativeTurnSpeed;
            //     }
            // }
            // else
            // {
            //     if (this.IsReversedTurn(chassis.EffectiveTurnAxis, relativeTurnSpeed))
            //     {
            //         num = node.speedConfig.ReverseTurnAcceleration * 0.01745329f;
            //     }
            //     num3 = ((chassis.EffectiveTurnAxis * num) * slopeCoeff) * dt;
            //     if ((chassis.EffectiveMoveAxis == -1f) && chassisConfig.ReverseBackTurn)
            //     {
            //         num3 = -num3;
            //     }
            // }
            // return Mathf.Clamp((float)(relativeTurnSpeed + num3), (float)(-maxTurnSpeed * num2), (float)(maxTurnSpeed * num2));
        }

        // Этот метод, вероятно, больше не нужен, т.к. смуферы создаются в TankChassisManager
        // public void ResetTankChassis(SingleNode<ChassisSmootherComponent> smoother, SingleNode<SpeedComponent> speed)
        // {
        //     smoother.component.maxSpeedSmoother.Reset(speed.component.Speed);
        //     smoother.component.maxTurnSpeedSmoother.Reset(speed.component.TurnSpeed);
        // }

        // Подпись изменена
        public void SetTankCollisionLayerMask(TankChassis chassisData, LayerMask layerMask)
        {
            chassisData.Track.LeftTrack.SetRaycastLayerMask(layerMask);
            chassisData.Track.RightTrack.SetRaycastLayerMask(layerMask);
        }

        // Подпись изменена
        private void UpdateInput(TankChassis chassisData, bool inputEnabled)
        {
            ChassisComponent chassis = chassisData.Chassis;
            bool flag = true; //TODO: Заменить на реальную проверку, если танк может двигаться
            chassis.EffectiveMoveAxis = !flag ? 0f : chassis.MoveAxis;
            chassis.EffectiveTurnAxis = !flag ? 0f : chassis.TurnAxis;
        }

        // Подпись изменена
        public TankChassis UpdateSelfInput(TankChassis chassisData, bool inputEnabled, bool inverse)
        {
            ChassisComponent chassis = chassisData.Chassis;
            // ... (старый код Input закомментирован)
            
            // Изменено: KeyList -> Key
            float x = 0f; //inputEnabled ? (InputService.io.GetKeyStateF(Key.A) - InputService.io.GetKeyStateF(Key.D)) : 0f;
            float y = 0f; //inputEnabled ? (InputService.io.GetKeyStateF(Key.S) - InputService.io.GetKeyStateF(Key.W)) : 0f;
            
            if (inverse && (y < 0f))
            {
                x *= -1f;
            }
            Vector2 vector = new Vector2(chassis.TurnAxis, chassis.MoveAxis);
            Vector2 vector2 = new Vector2(x, y);
            if (vector2 != vector)
            {
                chassis.TurnAxis = x;
                chassis.MoveAxis = y;
                bool flag = true; //TODO: Заменить на реальную проверку, если танк может двигаться
                chassis.EffectiveMoveAxis = !flag ? 0f : chassis.MoveAxis;
                chassis.EffectiveTurnAxis = !flag ? 0f : chassis.TurnAxis;
            }
            return chassisData;
        }

        // Подпись изменена
        private bool UpdateSuspensionContacts(TankChassis chassisData, float dt, float updatePeriod)
        {
            TrackComponent trackComponent = chassisData.Track;
            float springCoeff = chassisData.Chassis.SpringCoeff; // Коэффициент уже должен быть рассчитан
            
            bool rightOnGround = trackComponent.RightTrack.UpdateSuspensionContacts(dt, updatePeriod, springCoeff);
            bool leftOnGround = trackComponent.LeftTrack.UpdateSuspensionContacts(dt, updatePeriod, springCoeff);
            return leftOnGround && rightOnGround;
            // ... (старый код закомментирован)
        }

        // ... (Классы Node удалены)
    }
}
