using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using UnityMockAnalog.Physics;
using UnityMockAnalog.Raycast;

namespace SecuredSpace.Important.Raven
{
    public class Track
    {
        // ... (свойства без изменений API)
        public SuspensionRay[] rays;
        public float animationSpeed;
        public int side;
        public int numContacts;
        public Vector3 averageSurfaceVelocity = Vector3.Zero;
        public Vector3 averageVelocity = Vector3.Zero;

        public Track(ProxyRigidbody rigidbody, int numRays, Vector3 trackCenterPosition, float trackLength, ChassisConfigComponent chassisConfig, ChassisComponent chassis, int side, float damping)
        {
            this.side = side;
            this.CreateSuspensionRays(rigidbody, numRays, trackCenterPosition, trackLength, chassisConfig, chassis, damping);
        }

        private void CreateSuspensionRays(ProxyRigidbody rigidbody, int numRays, Vector3 trackCenterPosition, float trackLength, ChassisConfigComponent chassisConfig, ChassisComponent chassis, float damping)
        {
            rays = new SuspensionRay[chassisConfig.NumRaysPerTrack];
            float step = trackLength / (rays.Length - 1);

            for (int i = 0; i < chassisConfig.NumRaysPerTrack; i++)
            {
                // Coordinate system: Z is negated for forward/backward placement
                // Изменено: .x, .y, .z -> .X, .Y, .Z
                Vector3 origin = new Vector3(trackCenterPosition.X, trackCenterPosition.Y, (trackCenterPosition.Z - (0.5f * trackLength)) + (i * step));
                rays[i] = new SuspensionRay(rigidbody, origin, Vector3.Down, chassisConfig, chassis, damping);
            }
            // this.rays = new SuspensionRay[numRays];
            // float num = trackLength / ((float)(this.rays.Length - 1));
            // for (int i = 0; i < numRays; i++)
            // {
            //     Vector3 origin = new Vector3(trackCenterPosition.x, trackCenterPosition.y, (trackCenterPosition.z + (0.5f * trackLength)) - (i * num));
            //     this.rays[i] = new SuspensionRay(rigidbody, origin, Vector3.Down, chassisConfig, chassis, damping);
            // }
        }

        public void SetAnimationSpeed(float targetValue, float delta)
        {
            float num;
            if (this.animationSpeed < targetValue)
            {
                num = this.animationSpeed + delta;
                this.animationSpeed = (num <= targetValue) ? num : targetValue;
            }
            else if (this.animationSpeed > targetValue)
            {
                num = this.animationSpeed - delta;
                this.animationSpeed = (num >= targetValue) ? num : targetValue;
            }
        }

        public void SetRaycastLayerMask(LayerMask layerMask)
        {
            //////////////////++++++++
            for (int i = 0; i < this.rays.Length; i++)
            {
                this.rays[i].layerMask = layerMask;
            }
        }

        public void UpdateRigidbody(ProxyRigidbody rigidbody)
        {
            ////////////+++
            foreach (SuspensionRay ray in this.rays)
            {
                ray.rigidbody = rigidbody;
            }
        }

        // Добавлен springCoeff в параметры
        public bool UpdateSuspensionContacts(float dt, float updatePeriod, float springCoeff)
        {
            numContacts = 0;
            bool allRaysHit = true;
            
            foreach (var ray in rays)
            {
                ray.Update(dt, updatePeriod);
                if (ray.hasCollision)
                {
                    numContacts++;
                    // Применяем силу пружины здесь, используя переданный коэффициент
                    ray.ApplySpringForce(dt, springCoeff);
                }
                else
                {
                    allRaysHit = false;
                }
            }
            
            if (!allRaysHit && updatePeriod > 0f)
            {
                foreach (var ray in rays)
                {
                    ray.ResetContinuousRaycast();
                }
            }

            return allRaysHit;
            
            // this.numContacts = 0;
            // this.averageSurfaceVelocity = Vector3.Zero;
            // this.averageVelocity = Vector3.Zero;
            // bool flag = true;
            // for (int i = 0; i < this.rays.Length; i++)
            // {
            //     SuspensionRay ray = this.rays[i];
            //     ray.Update(dt, updatePeriod);
            //     flag &= ray.hasCollision;
            //     if (ray.hasCollision)
            //     {
            //         this.numContacts++;
            //         this.averageSurfaceVelocity += ray.surfaceVelocity;
            //         this.averageVelocity += ray.velocity;
            //     }
            // }
            // if (!flag && (updatePeriod > 0f))
            // {
            //     for (int j = 0; j < this.rays.Length; j++)
            //     {
            //         this.rays[j].ResetContinuousRaycast();
            //     }
            // }
            // if (this.numContacts > 1)
            // {
            //     this.averageSurfaceVelocity /= (float)this.numContacts;
            //     this.averageVelocity /= (float)this.numContacts;
            // }
            // return flag;
        }
    }
}
