using System.Collections.Generic;
using Godot;
using UnityMockAnalog.Physics;
using UnityMockAnalog.Raycast;

namespace SecuredSpace.Important.Raven
{
    /// <summary>
    /// Центральный OOP-контейнер для всех данных шасси.
    /// </summary>
    public class TankChassis
    {
        // ... (свойства без изменений API)
        public RigidbodyComponent Rigidbody { get; set; }
        public ChassisConfigComponent ChassisConfig { get; set; }
        public TankCollidersComponent TankColliders { get; set; }
        public SpeedComponent Speed { get; set; }
        public WeightComponent Weight { get; set; }
        public DampingComponent Damping { get; set; }

        public ChassisComponent Chassis { get; set; }
        public EffectiveSpeedComponent EffectiveSpeed { get; set; }
        public TrackComponent Track { get; set; }
        public ChassisSmootherComponent ChassisSmoother { get; set; }
        public SpeedConfigComponent SpeedConfig { get; set; }
        
        public CameraVisibleTriggerComponent CameraVisibleTrigger { get; set; } 

        public TankJumpComponent TankJump { get; set; }
        public GameTankSettingsComponent Settings { get; set; }

        public float OriginalLinearDamp { get; set; }
        public float OriginalAngularDamp { get; set; }
    }
    public partial class CameraVisibleTriggerComponent : Node3D
    {
        public bool IsVisibleAtRange(float testRange) =>
            this.IsVisibleCamera && (this.DistanceToCamera < testRange);

        private void OnBecameInvisible()
        {
            this.IsVisibleCamera = false;
        }

        private void OnBecameVisible()
        {
            this.IsVisibleCamera = true;
        }

        public Node3D MainCameraTransform { get; set; }

        public bool IsVisibleCamera { get; set; }

        public float DistanceToCamera =>
            (this.MainCameraTransform == null) ? 0f : new Vector3().Distance(this.MainCameraTransform.GlobalPosition, base.GlobalPosition);
    }

    // ... (Остальные классы данных не наследуются от узлов Godot, без изменений)
    
    public class ChassisComponent
    {
        // ...
        public void Reset()
        {
            this.MoveAxis = 0f;
            this.TurnAxis = 0f;
            this.EffectiveMoveAxis = 0f;
            this.SpringCoeff = 0f;
        }

        public float MoveAxis { get; set; }

        public float TurnAxis { get; set; }

        public float EffectiveMoveAxis { get; set; }

        public float EffectiveTurnAxis { get; set; }

        public float SpringCoeff { get; set; }
    }
    
    public class ChassisSmootherComponent
    {
        public SimpleValueSmoother maxSpeedSmoother = new SimpleValueSmoother(1f, 10f, 0f, 0f);
        public SimpleValueSmoother maxTurnSpeedSmoother = new SimpleValueSmoother(17.18873f, 10f, 0f, 0f);
    }
    
    public class DampingComponent
    {
        public float Damping { get; set; }
    }
    
    public class EffectiveSpeedComponent
    {
        public float MaxSpeed { get; set; }

        public float MaxTurnSpeed { get; set; }
    }
    
    public class GameTankSettingsComponent
    {
        public bool MovementControlsInverted { get; set; }

        public bool DamageInfoEnabled { get; set; }

        public bool HealthFeedbackEnabled { get; set; }

        public bool SelfTargetHitFeedbackEnabled { get; set; }
    }
    
    public class SpeedConfigComponent
    {
        public float ReverseAcceleration { get; set; }

        public float SideAcceleration { get; set; }

        public float TurnAcceleration { get; set; }

        public float ReverseTurnAcceleration { get; set; }
    }

    public class TankJumpComponent //: SharedChangeableComponent
    {
        // ... (логика без изменений API)
        public static float START_TIME = 0.06f;
        public static float NEAR_START_TIME = 0.2f;
        public static float JUMP_MAX_TIME = 10f;
        public static float SLOWDOWN_TIME = 3f;

        public void FinishAndSlowdown()
        {
            if (!this.Slowdown)
            {
                this.Slowdown = true;
                this.SlowdownStartTime = TimeService.timeSinceLevelLoad;
            }
        }

        public float GetSlowdownLerp()
        {
            if (this.isNearBegin())
            {
                return 0f;
            }
            if (!this.Slowdown)
            {
                return 0f;
            }
            float num = Mathf.Clamp((float)((TimeService.timeSinceLevelLoad - this.SlowdownStartTime) / (SLOWDOWN_TIME * 0.8f)), (float)0f, (float)1f);
            return (num * num);
        }

        public bool isBegin() =>
            this.OnFly && ((TimeService.timeSinceLevelLoad - this.StartTime) < START_TIME);

        public bool isFinished() =>
            (!this.OnFly || ((TimeService.timeSinceLevelLoad - this.StartTime) > JUMP_MAX_TIME)) || (this.Slowdown && ((TimeService.timeSinceLevelLoad - this.SlowdownStartTime) > SLOWDOWN_TIME));

        public bool isNearBegin() =>
            this.OnFly && ((TimeService.timeSinceLevelLoad - this.StartTime) < NEAR_START_TIME);

        public void StartJump(Vector3 velocity)
        {
            this.StartTime = TimeService.timeSinceLevelLoad;
            this.Velocity = velocity;
            this.OnFly = true;
            this.Slowdown = false;
            this.OnChange();
        }

        public float StartTime { get; set; }

        public Vector3 Velocity { get; set; }

        public bool OnFly { get; set; }

        public bool Slowdown { get; set; }

        public float SlowdownStartTime { get; set; }
        
        private object entity; // Тип изменен на object для совместимости, т.к. Entity удален

        public void AttachedToEntity(object entity)
        {
            this.entity = entity;
        }

        public void DetachedFromEntity(object entity)
        {
            this.entity = null;
        }

        public void OnChange()
        {

        }
    }
    
    public class TrackComponent
    {
        public Track LeftTrack { get; set; }

        public Track RightTrack { get; set; }
    }
    
    public class WeightComponent
    {
        public float Weight { get; set; }
    }
    
    public class RigidbodyComponent
    {
        public RigidbodyComponent()
        {
        }

        public RigidbodyComponent(ProxyRigidbody rigidbody)
        {
            this.Rigidbody = rigidbody;
            cacheRigidbodyAngularDrag = rigidbody.AngularDamp;
            cacheRigidbodyDrag = rigidbody.LinearDamp;
        }

        public ProxyRigidbody Rigidbody { get; set; }
        public float cacheRigidbodyAngularDrag;
        public float cacheRigidbodyDrag;
    }
    
    public class SpeedComponent
    {
        public float Speed { get; set; }

        public float TurnSpeed { get; set; }

        public float Acceleration { get; set; }
    }
    
    public class TankCollidersComponent
    {
        public CollisionShape3D BoundsCollider { get; set; }

        //public BoxCollider SideDamperCollider { get; set; }

        public CollisionObject3D TankToTankCollider { get; set; }

        public CollisionObject3D TankToStaticTopCollider { get; set; }

        public List<CollisionObject3D> TargetingColliders { get; set; }

        public List<CollisionObject3D> VisualTriggerColliders { get; set; }

        public List<CollisionObject3D> TankToStaticColliders { get; set; }

        public Vector3 Extends { get; set; }
    }

    public class ChassisConfigComponent
    {
        public ProxyRigidbody rigidbody { get; set; }
        public bool ReverseBackTurn { get; set; }

        public float TrackSeparation { get; set; }

        public float SuspensionRayOffsetY { get; set; }

        public int NumRaysPerTrack { get; set; }

        public float MaxRayLength { get; set; }

        public float NominalRayLength { get; set; }

        public LayerMask trackLayerMask { get; set; }
    }
}
