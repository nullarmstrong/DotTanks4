#if UNITY
using SecuredSpace.Battle.Tank.Hull;
using SecuredSpace.Battle.Tank.Turret;
using UTanksClient.ECS.Events.Battle.TankEvents;
#endif
using SecuredSpace.Important.Raven;
using SecuredSpace.UnityExtend;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Godot.Collections;
using UTanksClient;
using NECS;
using NECS.Core.Logging;
using NECS.ECS.Types.AtomicType;
using UnityMockAnalog.Raycast;
using NECS.Harness.Model;
using NECS.GameEngineAPI;
using UnityMockAnalog.Physics;

namespace SecuredSpace.Important.TPhysics
{
    public partial class TankChassisManager : EngineApiObjectBehaviour
    {
        public ChassisSystem MainChassisSystem;
        
        // Замена для всех ECS-объектов
        public TankChassis ChassisData { get; private set; }

        // ... (старые поля закомментированы)
        
        // Изменено: CollisionShape -> CollisionShape3D
        public CollisionShape3D MainBoundsCollider; // Оставляем, т.к. используется в Start()
        public ProxyRigidbody rigidBodyInstance;
        // Изменено: RigidBody -> RigidBody3D
        public RigidBody3D realRigidBodyInstance;
#if UNITY
        public HullManager parentHullManager;
        
        public MoveCommandEvent preparedMovementEvent = new MoveCommandEvent();
        
        public TurretRotaion turretRotation;
#endif

        public bool isTankOnGround
        {
            get
            {
                try
                {
                    // Путь к данным обновлен
                    return ChassisData.Track.LeftTrack.numContacts + ChassisData.Track.RightTrack.numContacts > 0;
                }
                catch
                {
                    NLogger.Log("Error: chassis not initialized");
                }
                return false;
            }
        }

        [Export]
        NodePath hullModelPath;
        [Export]
        NodePath hullConvexPath;

        [Export]
        public bool Inited;

        // ... (Экспортируемые поля остаются без изменений) ...
        [Export]
        public bool LoggerHidder
        {
            set
            {
                NLogger.LoggerHidder = value;
            }
            get
            {
                return NLogger.LoggerHidder;
            }
        }
        [Export]
        public float TurnSpeed = 10f;
        [Export]
        public float Acceleration = 10f;
        [Export]
        public float Speed = 10f;
        [Export]
        public float MaxRayLength = 100f;
        [Export]
        public float NominalRayLength = 100f;
        [Export]
        public int NumRaysPerTrack = 100;
        [Export]
        public float SuspensionRayOffsetY = 10f;
        [Export]
        public float TrackSeparation = 1f;
        [Export]
        public float Damping = 0f;
        [Export]
        public float Weight = 1000f;
        [Export]
        public float rigidbodyDrag = 0f;
        [Export]
        public float rigidbodyAngularDrag = 0.3f;
        [Export]
        public float ReverseAcceleration = 10f;
        [Export]
        public float ReverseTurnAcceleration = 10f;
        [Export]
        public float SideAcceleration = 30f;
        [Export]
        public float TurnAcceleration = 50f;
        [Export]
        public float SideSprindDamperDelta = 0.000025f;
        [Export]
        public float FrontSpringDamperDelta = 0.000005f;
        [Export]
        public float maxSpeedSmoothStart = 10f;
        [Export]
        public float maxSpeedSmoothFinal = 20f;
        [Export]
        public float maxTurnSpeedSmootherStart = 30f;
        [Export]
        public float maxTurnSpeedSmootherFinal = 40f;
        [Export]
        public float SpringScaler = 2f;
        [Export]
        public float SpringCoef = 0f;
        [Export]
        public float SideDamperScaler = 2f;
        [Export]
        public float SwingCoef = 1f;
        [Export]
        public bool TankMovable = false;
        [Export]
        public float TorqueAcceleration;

        public float StartTorqueStrength;
        public float SideTorqueDamper;
        [Export]
        public bool StopTank = false;
        public LayerMask currentLayerMask;

        public override void Start()
        {
            // Изменено: RigidBody -> RigidBody3D
            realRigidBodyInstance = GetParent<ChassisSystem>(); // ChassisSystem теперь RigidBody3D
            rigidBodyInstance = GetParent().GetParent().GetChild<ProxyRigidbody>(0);
            rigidBodyInstance.targetRigidbbody = realRigidBodyInstance;
            currentLayerMask = LayerMask.GetMask("ground");//, "playableobjects"
            
            // Изменено: MeshInstance -> MeshInstance3D, CreateConvexCollision() -> CreateConvexCollision(true, true)
            (GetNode(hullModelPath) as MeshInstance3D).CreateConvexCollision(true, true);
            // Изменено: CollisionShape -> CollisionShape3D
            MainBoundsCollider = GetNode(hullConvexPath) as CollisionShape3D;
            // Изменено: CollisionShape -> CollisionShape3D
            MainBoundsCollider.Shape = GetNode(hullModelPath).GetChild(0).GetChild<CollisionShape3D>(0).Shape;
            GetNode(hullModelPath).RemoveChild(GetNode(hullModelPath).GetChild(0));
        }

        public override void OnEnable()
        {
            ApplyPhysics();
        }

        public void HotApplyPhysics()
        {
            // Пути к данным обновлены
            ChassisData.SpeedConfig.ReverseAcceleration = ReverseAcceleration;
            ChassisData.SpeedConfig.ReverseTurnAcceleration = ReverseTurnAcceleration;
            ChassisData.SpeedConfig.SideAcceleration = SideAcceleration;
            ChassisData.SpeedConfig.TurnAcceleration = TurnAcceleration;
            ChassisData.Speed.TurnSpeed = TurnSpeed;
            ChassisData.Speed.Acceleration = Acceleration;
            ChassisData.Speed.Speed = Speed;
            MainChassisSystem.SpringScaler = SpringScaler;
            MainChassisSystem.SpringCoefManual = SpringCoef;
            MainChassisSystem.SideDamperScaler = SideDamperScaler;
            MainChassisSystem.SideSprindDamperDelta = SideSprindDamperDelta;
            MainChassisSystem.FrontSpringDamperDelta = FrontSpringDamperDelta;
            MainChassisSystem.SwingCoef = SwingCoef;
        }

        public void ApplyPhysics()
        {
            MainChassisSystem = new ChassisSystem
            {
                SpringScaler = SpringScaler,
                SpringCoefManual = SpringCoef,
                SideDamperScaler = SideDamperScaler,
                SideSprindDamperDelta = SideSprindDamperDelta,
                FrontSpringDamperDelta = FrontSpringDamperDelta,
                SwingCoef = SwingCoef,
                chassisManager = this,
            };

            // 1. Создаем главный OOP-контейнер
            ChassisData = new TankChassis();

            // 2. Инициализируем Rigidbody и его компонент
            var rigidbodyUC = this.rigidBodyInstance;
            rigidbodyUC.AngularDamp = rigidbodyAngularDrag;
            rigidbodyUC.LinearDamp = rigidbodyDrag;
            ChassisData.Rigidbody = new RigidbodyComponent(rigidbodyUC);

            // 3. Заполняем ChassisData всеми компонентами-данными
            ChassisData.Speed = new SpeedComponent
            {
                TurnSpeed = TurnSpeed,
                Acceleration = Acceleration,
                Speed = Speed
            };
            
            ChassisData.TankColliders = new TankCollidersComponent
            {
                BoundsCollider = MainBoundsCollider,
            };

            ChassisData.ChassisConfig = new ChassisConfigComponent
            {
                MaxRayLength = MaxRayLength,
                NominalRayLength = NominalRayLength,
                NumRaysPerTrack = NumRaysPerTrack,
                ReverseBackTurn = false,
                SuspensionRayOffsetY = SuspensionRayOffsetY,
                TrackSeparation = TrackSeparation,
                trackLayerMask = currentLayerMask,
                rigidbody = rigidbodyUC
            };

            ChassisData.Damping = new DampingComponent { Damping = Damping };
            ChassisData.Weight = new WeightComponent { Weight = Weight };

            ChassisData.ChassisSmoother = new ChassisSmootherComponent
            {
                maxSpeedSmoother = new SimpleValueSmoother(maxSpeedSmoothStart, maxSpeedSmoothFinal, 0f, 0f),
                maxTurnSpeedSmoother = new SimpleValueSmoother(maxTurnSpeedSmootherStart, maxTurnSpeedSmootherFinal, 0f, 0f)
            };

            ChassisData.SpeedConfig = new SpeedConfigComponent
            {
                ReverseAcceleration = ReverseAcceleration,
                ReverseTurnAcceleration = ReverseTurnAcceleration,
                SideAcceleration = SideAcceleration,
                TurnAcceleration = TurnAcceleration
            };

            ChassisData.Settings = new GameTankSettingsComponent
            {
                DamageInfoEnabled = false,
                HealthFeedbackEnabled = false,
                MovementControlsInverted = false,
                SelfTargetHitFeedbackEnabled = false
            };

            ChassisData.TankJump = new TankJumpComponent { };
            
            // 4. Передаем заполненный объект в систему для инициализации (создания треков и т.д.)
            MainChassisSystem.InitTankChassis(ChassisData);

            // 5. Удаляем старый код (chassisNode, entity.AddComponent и т.д.)

            Inited = true;
        }

        public override void FixedUpdate(float deltaTime)
        {
            if (Inited && !StopTank)
            {
                // ...
                MainChassisSystem.FixedUpdate(ChassisData, deltaTime, TankMovable);
#if UNITY
                NetworkPositionSynchronization(ChassisData);
#endif
                NetworkPositionStatementsManager(ChassisData);
            }
        }

#if UNITY
        private MoveCommandEvent lastSynchroniztionMovementEvent;
        private bool lastSyncPacketApplied = false;
        public void SynchronizePosition(MoveCommandEvent rawMovementEvent)
        {
            lastSynchroniztionMovementEvent = rawMovementEvent;
            lastSyncPacketApplied = false;
        }

#endif

        private Vector3 interpolateVector3d(Vector3 original, Vector3 target, float smooth)
        {
            // Изменено: .x, .y, .z -> .X, .Y, .Z
            Vector3 result = Vector3.Zero;
            result.X = original.X + (target.X - original.X) * smooth;
            result.Y = original.Y + (target.Y - original.Y) * smooth;
            result.Z = original.Z + (target.Z - original.Z) * smooth;
            return result;
        }

        // Подпись изменена
        private void NetworkPositionStatementsManager(TankChassis chassisData)
        {
            #if UNITY
            if(!this.TankMovable && lastSynchroniztionMovementEvent != null && lastSynchroniztionMovementEvent.EntityOwnerId != 0)
            {
                if (!lastSyncPacketApplied)
                {
                    this.transform.Position = Vector3.Lerp(this.transform.Position, lastSynchroniztionMovementEvent.position.ConvertToUnityVector3Constant007Scaling(), 0.5f);
                    this.transform.localRotation = Quaternion.Lerp(this.transform.localRotation, lastSynchroniztionMovementEvent.rotation.GetNum(), 0.5f);
                    this.turretRotation.transform.localRotation = Quaternion.Lerp(this.turretRotation.transform.localRotation, lastSynchroniztionMovementEvent.turretRotation.GetNum(), 1f);
                    // Путь к данным обновлен
                    chassisData.Rigidbody.Rigidbody.velocity = Vector3.Lerp(chassisData.Rigidbody.Rigidbody.velocity, lastSynchroniztionMovementEvent.velocity.ConvertToUnityVector3(), 0.5f);
                    chassisData.Rigidbody.Rigidbody.angularVelocity = Vector3.Lerp(chassisData.Rigidbody.Rigidbody.angularVelocity, lastSynchroniztionMovementEvent.angularVelocity.ConvertToUnityVector3(), 0.5f);
                    lastSyncPacketApplied = true;
                }
                // Путь к данным обновлен
                chassisData.Chassis.MoveAxis = lastSynchroniztionMovementEvent.TankMoveControl;
                chassisData.Chassis.TurnAxis = lastSynchroniztionMovementEvent.TankTurnControl;
                chassisData.Chassis.EffectiveMoveAxis = lastSynchroniztionMovementEvent.TankMoveControl;
                chassisData.Chassis.EffectiveTurnAxis = lastSynchroniztionMovementEvent.TankTurnControl;
                
                turretRotation.ExternalManagement(lastSynchroniztionMovementEvent.WeaponRotation, lastSynchroniztionMovementEvent.WeaponRotationControl);
            }
            #endif
        }

        public bool PreparedToSend = false;
        private float EffectiveMoveLastSend;
        private float EffectiveMoveHistorycal;
        private int EffectiveMoveHistorycalDirection; //-1 - down; 0 - stay; 1 - up 
        private float EffectiveTurnLastSend;
        private float EffectiveTurnHistorycal;
        private int EffectiveTurnHistorycalDirection; //-1 - down; 0 - stay; 1 - up 
        private Vector3 HullSpeedLastSend;
        private float HullSpeedHistorycal;
        private int HullSpeedHistorycalDirection; //-1 - down; 0 - stay; 1 - up
        private float TurretSpeedLastSend;
        private float TurretSpeedHistorycal;
        private int TurretSpeedHistorycalDirection; //-1 - down; 0 - stay; 1 - up 

#if UNITY
        // Подпись изменена
        void NetworkPositionSynchronization(TankChassis chassisData)
        {
            if(TankMovable)
            {
                // Путь к данным обновлен
                if ((chassisData.Track.LeftTrack.numContacts > 0 || chassisData.Track.RightTrack.numContacts > 0))
                {
                    #region EffectiveMoveHistorycal
                    // Путь к данным обновлен
                    if (EffectiveMoveHistorycal == chassisData.Chassis.EffectiveMoveAxis)
                    {
                        EffectiveMoveHistorycal = chassisData.Chassis.EffectiveMoveAxis;
                        EffectiveMoveHistorycalDirection = 0;
                    }
                    if (EffectiveMoveHistorycal > chassisData.Chassis.EffectiveMoveAxis)
                    {
                        EffectiveMoveHistorycal = chassisData.Chassis.EffectiveMoveAxis;
                        EffectiveMoveHistorycalDirection = 1;
                    }
                    if (EffectiveMoveHistorycal < chassisData.Chassis.EffectiveMoveAxis)
                    {
                        EffectiveMoveHistorycal = chassisData.Chassis.EffectiveMoveAxis;
                        EffectiveMoveHistorycalDirection = -1;
                    }
                    if (EffectiveMoveLastSend != EffectiveMoveHistorycal)
                    {
                        EffectiveMoveLastSend = EffectiveMoveHistorycal;
                        PreparedToSend = true;
                    }
                    #endregion

                    #region EffectiveTurnHistorycal
                    // Путь к данным обновлен
                    if (EffectiveTurnHistorycal == chassisData.Chassis.EffectiveTurnAxis)
                    {
                        EffectiveTurnHistorycal = chassisData.Chassis.EffectiveTurnAxis;
                        EffectiveTurnHistorycalDirection = 0;
                    }
                    if (EffectiveTurnHistorycal > chassisData.Chassis.EffectiveTurnAxis)
                    {
                        EffectiveTurnHistorycal = chassisData.Chassis.EffectiveTurnAxis;
                        EffectiveTurnHistorycalDirection = 1;
                    }
                    if (EffectiveTurnHistorycal < chassisData.Chassis.EffectiveTurnAxis)
                    {
                        EffectiveTurnHistorycal = chassisData.Chassis.EffectiveTurnAxis;
                        EffectiveTurnHistorycalDirection = -1;
                    }
                    if (EffectiveTurnLastSend != EffectiveTurnHistorycal)
                    {
                        EffectiveTurnLastSend = EffectiveTurnHistorycal;
                        PreparedToSend = true;
                    }
                    #endregion

                    #region HullSpeedHistorycal
                    // Путь к данным обновлен
                    int newHullSpeedDirectonValue = 0;
                    // Изменено: .velocity.magnitude -> .LinearVelocity.Length()
                    float currentSpeed = chassisData.Rigidbody.Rigidbody.LinearVelocity.Length();
                    if (HullSpeedHistorycal == currentSpeed)
                    {
                        HullSpeedHistorycal = currentSpeed;
                        newHullSpeedDirectonValue = 0;
                    }
                    if (HullSpeedHistorycal > currentSpeed)
                    {
                        HullSpeedHistorycal = currentSpeed;
                        newHullSpeedDirectonValue = 1;
                    }
                    if (HullSpeedHistorycal < currentSpeed)
                    {
                        HullSpeedHistorycal = currentSpeed;
                        newHullSpeedDirectonValue = -1;
                    }
                    if (HullSpeedHistorycalDirection != newHullSpeedDirectonValue)
                    {
                        // Изменено: .velocity -> .LinearVelocity
                        HullSpeedLastSend = chassisData.Rigidbody.Rigidbody.LinearVelocity;
                        //PreparedToSend = true;
                    }
                    HullSpeedHistorycalDirection = newHullSpeedDirectonValue;
                    #endregion

                    #region TurretTurnHistorycal
                    if (turretRotation != null)
                    {
                        int newTurretSpeedDirectonValue = 0;
                        float turretControl = (turretRotation.LeftTurn * -1 + turretRotation.RightTurn);
                        if (TurretSpeedHistorycal == turretControl)
                        {
                            TurretSpeedHistorycal = turretControl;
                            newTurretSpeedDirectonValue = 0;
                        }
                        if (TurretSpeedHistorycal > turretControl)
                        {
                            TurretSpeedHistorycal = turretControl;
                            newTurretSpeedDirectonValue = 1;
                        }
                        if (TurretSpeedHistorycal < turretControl)
                        {
                            TurretSpeedHistorycal = turretControl;
                            newTurretSpeedDirectonValue = -1;
                        }
                        if (TurretSpeedHistorycalDirection != newTurretSpeedDirectonValue)
                        {
                            TurretSpeedLastSend = turretControl;
                            PreparedToSend = true;
                        }
                        TurretSpeedHistorycalDirection = newTurretSpeedDirectonValue;
                    }
                    #endregion
                }

                #region PrepareToSend
                preparedMovementEvent.position = Vector3S.ConvertToVector3SUnScaling(this.Position, Const.ResizeResourceConst);
                // Изменено: new Basis(...).Quat() -> new Basis(...).GetRotationQuaternion()
                preparedMovementEvent.rotation = new QuaternionS(new Basis(this.Rotation).GetRotationQuaternion());
                preparedMovementEvent.EntityOwnerId = parentHullManager.parentTankManager.ManagerEntityId;
                preparedMovementEvent.TankMoveControl = EffectiveMoveLastSend;
                preparedMovementEvent.TankTurnControl = EffectiveTurnLastSend;
                preparedMovementEvent.velocity = new Vector3S(HullSpeedLastSend);
                preparedMovementEvent.WeaponRotation = turretRotation.nowSpeed;
                preparedMovementEvent.WeaponRotationControl = TurretSpeedLastSend;
                preparedMovementEvent.turretRotation = new QuaternionS(parentHullManager.parentTankManager.Turret.transform.localRotation);
                #endregion


                if (PreparedToSend)
                {
                    preparedMovementEvent.instanceId = Guid.NewGuid().GuidToLongR();
                    preparedMovementEvent.cachedGameDataEvent = null;
                    #if UNITY
                    ClientNetworkService.instance.Socket.SendAsync(preparedMovementEvent.GetNetworkPacket());
                    #endif
                    PreparedToSend = false;
                }
            }
            
        }
        #endif
    
    }
}
