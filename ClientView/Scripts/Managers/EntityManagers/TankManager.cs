#if UNITY
using UTanksClient.ECS.Components.Battle;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SecuredSpace.Important.Raven;
using Godot;
using Godot.Collections;
using UTanksClient;
using UTanksClient.ECS.Components;
using UTanksClient.ECS.Components.Battle;
using UTanksClient.ECS.Components.Battle.Energy;
using UTanksClient.ECS.Components.Battle.Health;
using UTanksClient.ECS.Components.Battle.Weapon;
using UTanksClient.ECS.Components.User;
using NECS.ECS.ECSCore;
using UTanksClient.ECS.Events.Battle.TankEvents;
using UTanksClient.ECS.Events.Battle.TankEvents.Shooting;
using NECS.Harness.Services;
using SecuredSpace.Battle.Tank.Turret;
using SecuredSpace.Important.Aim;
using SecuredSpace.Battle.Tank.Hull;
using SecuredSpace.UI.GameUI;
using SecuredSpace.ClientControl.DBResources;
using System.Globalization;
using UTanksClient.ECS.ClientComponents.Battle;
using SecuredSpace.Important.TPhysics;
using NECS.Core.Logging;
using SecuredSpace.ClientControl.Model;
using SecuredSpace.ClientControl.Services;
using NECS;
using NECS.ECS.Types.AtomicType;
using UTanksClient.ECS.Types.Battle.Team;
using SecuredSpace.CameraControl;
using SecuredSpace.Settings;
using UTanksClient.ECS.Components.Battle.Location;
using SecuredSpace.AudioManager.Settings;
using SecuredSpace.Effects;
using SecuredSpace.UnityExtend;
using NECS.Harness.Model;
using UTanksClient.Extensions;
using NECS.ECS.DefaultsDB.ECSComponents;

namespace SecuredSpace.Battle.Tank
{
    public class TankManager : IEntityManager
    {
        public GameObject MainTankGameObject;
        public GameObject Hull;
        public GameObject HullModel;
        public GameObject Turret;
        public GameObject TurretModel;
        public ITurretVisualController turretVisualController;
        public IHullVisualController hullVisualController;
        public Dictionary<string, GameObject> HullAngleColliders = new Dictionary<string, GameObject>();
        public GameObject tankUI;
        public bool tankUIReleased = false;

        private BattleManager cacheBattleManager = null;
        public BattleManager battleManager
        {
            get
            {
                if(cacheBattleManager == null)
                {
                    cacheBattleManager = EntityGroupManagersStorageService.instance.GetGroupManagerCacheClientFirst<BattleManager, ECSEntity>(this.ConnectPoint.instanceId);
                }
                return cacheBattleManager;
            }
        }

        #region Links

        public GameObject TankFrictionCollidersObject;
        public GameObject TankBoundsObject;
        public GameObject HullCenterCollider;
        public GameObject HullBalanceCollider;
        public GameObject HullVisibleModel;
        public GameObject HullAngleColliderHeader;

        public RaycastAIM raycastAIM { 
            get
            {
                if(turretVisualController.raycastAIM == null)
                {
                    turretVisualController.raycastAIM = Turret.GetComponent<RaycastAIM>();
                }
                return turretVisualController.raycastAIM;
            }
            set => turretVisualController.raycastAIM = value; 
        }
        public CloseDistanceAIM closeDistanceAIM { get => turretVisualController.closeDistanceAIM; set => turretVisualController.closeDistanceAIM = value; }
        public List<GameObject> MuzzlePoints { get => turretVisualController.MuzzlePoints; set => turretVisualController.MuzzlePoints = value; }
        public GameObject MuzzlePointExample => turretVisualController.MuzzlePointExample;
        public GameObject MuzzlePoint { get => turretVisualController.MuzzlePoint; set => turretVisualController.MuzzlePoint = value; }
        public int selectedMuzzlePoint { get => turretVisualController.selectedMuzzlePoint; set => turretVisualController.selectedMuzzlePoint = value; }
        public GameObject MuzzleCheckPoint { get => turretVisualController.MuzzleCheckPoint; set => turretVisualController.MuzzleCheckPoint = value; }
        public ItemCard TurretResources { get => turretVisualController.TurretResources; set => turretVisualController.TurretResources = value; }
        public ItemCard HullResources { get => hullVisualController.HullResources; set => hullVisualController.HullResources = value; }
        public ConfigObj turretGameplayObj { get => turretVisualController.gameplayConfig; set => turretVisualController.gameplayConfig = value; }
        
        public ConfigObj hullGameplayObj { get => hullVisualController.gameplayConfig; set => hullVisualController.gameplayConfig = value; }

        #endregion

        public ITurret turretManager => turretVisualController.turretManager;
        public HullGhostChecker hullGhostChecker;
        public HullManager hullManager;
        public AudioAnchor hullAudioSource => hullManager.hullAudioSource;
        public AudioAnchor turretAudioSource => turretManager.weaponAudio;

        public AnimationScript tankExplosion;
        public AnimationScript tankExplosionSmoke;
        public AnimationScript tankExplosionShokWave;

        public long playerCommandEntityId;
        public bool TestingMode = false;
        public bool Ghost = false;
        public bool checkGhost = false;
        public bool deadTank = false;
        public bool firstSpawn = true;
        public bool TestRebuildHullAngleColliders = false;
        public string TeamColor;
        public Color NicknameColor;
        private float DestroyUpDirection = 410000;
        //============================

        private CameraControl.CameraController cameraController;
        protected override void FixedUpdateManager()
        {
            if (TestRebuildHullAngleColliders)
            {
                HullAngleColliders.Clear();
                for (int i = 0; i < hullVisualController.HullAngleColliderHeader.transform.childCount; i++)
                {
                    var child = hullVisualController.HullAngleColliderHeader.transform.GetChild(i);
                    HullAngleColliders.Add(child.name, child.gameObject);
                }
                TestRebuildHullAngleColliders = false;
            }
            if(firstSpawn)
            {
                if (hullManager.chassisManager.chassisNode != null)
                {
                    hullManager.chassisManager.chassisNode.track.LeftTrack.SetRaycastLayerMask(LayerMask.GetMask("ground"));
                    hullManager.chassisManager.chassisNode.track.RightTrack.SetRaycastLayerMask(LayerMask.GetMask("ground"));
                    firstSpawn = false;
                }
            }
            if (!ClientInitService.instance.LockInput && Input.GetKeyDown(KeyCode.Delete))
            {
                ClientNetworkService.instance.Socket.Send(new SelfDestructionRequestEvent().GetNetworkPacket());
            }
            if (!ClientInitService.instance.LockInput && Input.GetKeyUp(KeyCode.F) && ClientInitService.instance.CheckEntityIsPlayer(ManagerEntity) && !ManagerEntity.HasComponent(SpectatorSwitchCooldownComponent.Id))
            {
                if(cameraController == null)
                    cameraController = ClientInitService.instance.NowMainCamera.transform.parent.gameObject.GetComponent<CameraControl.CameraController>();
                cameraController.Follow = !cameraController.Follow;
                cameraController.SpectatorMode = !cameraController.SpectatorMode;
                ManagerEntity.AddComponent(new SpectatorSwitchCooldownComponent(0.3f).SetGlobalComponentGroup());
            }
        }

        public static TankManager Create(ECSEntity playerEntity, ECSEntity battleEntity)
        {
            var battleManager = EntityGroupManagersStorageService.instance.GetGroupManager<BattleManager, ECSEntity>(battleEntity);
            var PlayerTank = Instantiate(ResourcesService.instance.GetPrefab(PrefabID.PrefabsID.Tank), battleManager.MapManager.PlayersSpace.transform);
            var tankManager = PlayerTank.GetComponent<TankManager>();

            tankManager.ManagerEntity = playerEntity;
            battleEntity.GetComponent<BattleSimpleInfoComponent>().battleSimpleInfo.Commands.ForEach((command) =>
            {
                if (command.Value.commandPlayers.Keys.ToList().Contains(tankManager.ManagerEntityId))
                {
                    tankManager.playerCommandEntityId = command.Key;
                    tankManager.TeamColor = command.Value.TeamColor;
                    var teamColor = ColorEx.ToColor(TeamColors.colors[tankManager.TeamColor]);
                    var counterOffset = TeamColors.elementColorOffsets["nicknameColor"];
                    tankManager.NicknameColor = Color.Lerp(teamColor, ColorEx.ToColor(counterOffset.Item1), counterOffset.Item2);
                }
            });
            tankManager.RebuildTank(playerEntity);
            var turretRot = tankManager.Turret.GetComponent<TurretRotaion>();
            turretRot.turretBaseSound.audioStorage.Add(tankManager.TurretResources.GetElement<AudioSourceSetting>("turret").UpdateSettings("turret", true, 1f));
            turretRot.turretBaseSound.Build();
            if (ClientInitService.instance.CheckEntityIsPlayer(tankManager.ManagerEntity))
            {
                turretRot.Movable = true;
                tankManager.Hull.GetComponent<TankChassisManager>().TankMovable = true;
                var followingCamera = Instantiate(ResourcesService.instance.GetPrefab(PrefabID.PrefabsID.BattleCamera), battleManager.MapManager.PlayersSpace.transform);
                followingCamera.GetComponent<CameraController>().ownerManagerSpace = battleManager.MapManager;
                followingCamera.GetComponent<CameraController>().target = tankManager.Turret.transform;
                tankManager.gameObject.SetActive(false);
                ClientInitService.instance.MainCamera.SetActive(false);
                ClientInitService.instance.NowMainCamera = followingCamera.transform.GetChild(0).gameObject;
                ClientInitService.instance.anchorHandler.UpdateAnchors<PostProcessAnchor>((anchor) => true);
                UIService.instance.BackgroundUI.SetActive(false);
                battleManager.BattleSupplyUIPrepare(playerEntity, battleEntity.GetComponent<BattleComponent>());
            }

            if (!tankManager.tankUIReleased)
            {
                tankManager.tankUI = Instantiate(ResourcesService.instance.GetPrefab("TankUI"), UIService.instance.BattleUI.transform);
                tankManager.tankUI.transform.SetAsFirstSibling();
                tankManager.tankUI.GetComponent<Canvas>().enabled = true;
                tankManager.tankUI.GetComponent<TankUI>().parentTankManager = tankManager;
                tankManager.tankUIReleased = true;
            }

                tankManager.ManagerEntity = playerEntity;

            battleEntity.GetComponent<BattleSimpleInfoComponent>().battleSimpleInfo.Commands.ForEach((command) =>
            {
                if (command.Value.commandPlayers.Keys.ToList().Contains(tankManager.ManagerEntityId))
                {
                    tankManager.playerCommandEntityId = command.Key;
                    tankManager.TeamColor = command.Value.TeamColor;
                    var teamColor = ColorEx.ToColor(TeamColors.colors[tankManager.TeamColor]);
                    var counterOffset = TeamColors.elementColorOffsets["nicknameColor"];
                    tankManager.NicknameColor = Color.Lerp(teamColor, ColorEx.ToColor(counterOffset.Item1), counterOffset.Item2);
                }
            });
            tankManager.RebuildTank(playerEntity);
            tankManager.Hull.transform.localPosition = playerEntity.GetComponent<WorldPositionComponent>(WorldPositionComponent.Id).WorldPoint.Position.ConvertToUnityVector3Constant007Scaling();
            var rotation = playerEntity.GetComponent<WorldPositionComponent>(WorldPositionComponent.Id).WorldPoint.Rotation.ConvertToUnityVector3();
            tankManager.Hull.transform.localRotation = Quaternion.Euler(rotation.x, rotation.y, rotation.z);

            UTanksClient.ECS.Types.Battle.Command playerCommand = null;
            UTanksClient.ECS.Types.Battle.CommandPlayers commandPlayer = null;
            foreach (var command in battleEntity.GetComponent<BattleSimpleInfoComponent>().battleSimpleInfo.Commands)
            {
                foreach (var player in command.Value.commandPlayers)
                {
                    if (player.Key == playerEntity.instanceId)
                    {
                        playerCommand = command.Value;
                        commandPlayer = player.Value;
                    }
                }
            }
            if (commandPlayer != null)
                tankManager.tankUI.GetComponent<TankUI>().UpdateInfo(commandPlayer);

            if (!playerEntity.GetComponent<EntityManagersComponent>().TryGetValue<TankManager>(out _))
            {
                playerEntity.GetComponent<EntityManagersComponent>().Add(typeof(TankManager), tankManager);
            }
            tankManager.isPrefabScript = false;
            tankManager.GetComponentsInChildren<IManagableAnchor>().ForEach(x => x.ownerManagerSpace = tankManager);
            return tankManager;
        }

        public void ProcessedEvent(ECSEvent ecsEvent)
        {
#if AggressiveLog
            List<(string, object)> variableLogger = new List<(string, object)>();
            try
#endif
            {
                if (ecsEvent.EntityOwnerId != ClientNetworkService.instance.PlayerEntityId)
                {
                    (battleManager[ecsEvent.EntityOwnerId].GetComponent<EntityManagersComponent>()[typeof(TankManager)] as TankManager).turretManager.TurretInfluenceEvent(ManagerScope.instance.entityManager.EntityStorage[ecsEvent.EntityOwnerId], ecsEvent);
                }
            }
#if AggressiveLog
            catch (Exception ex)
            {
                string variableChecker = "";
                variableLogger.ForEach(x => variableChecker += x.Item1 + " = " + x.Item2 + "\n");
                NLogger.Error("TankProcessedEvent\n" + ex.Message + "\n" + ex.StackTrace + "\n" + variableChecker);
            }
#endif
        }
        public void ShotKickback(ECSEntity playerEntity)
        {
            
        }

        public void SpawnTank(ECSEntity player, WorldPoint spawnpoint)
        {
            //return;
#if AggressiveLog
            List<(string, object)> variableLogger = new List<(string, object)>();
            try
#endif
            {
                var tankManag = this;
                tankManag.Hull.transform.localPosition = spawnpoint.Position.ConvertToUnityVector3Constant007Scaling();
                tankManag.Hull.GetComponent<Rigidbody>().velocity = Vector3.zero;
                tankManag.Hull.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
                var rotation = spawnpoint.Rotation.ConvertToUnityVector3();
                tankManag.Hull.transform.localRotation = Quaternion.Euler(rotation.x, rotation.y, rotation.z);
                //tankManag.SetupColormap(tankManag.ColormapResources);
                tankManag.Turret.transform.localRotation = Quaternion.identity;
                if (tankManag.ManagerEntityId == ClientNetworkService.instance.PlayerEntityId)
                {
                    tankManag.hullManager.chassisManager.TankMovable = true;
                    tankManag.Turret.GetComponent<TurretRotaion>().Movable = true;
                }
                hullVisualController.SetupColormap(hullVisualController.ColormapResources);
                turretVisualController.SetupColormap(turretVisualController.ColormapResources);
                tankManag.hullManager.chassisManager.StopTank = false;
                tankManag.gameObject.SetActive(true);
            }
#if AggressiveLog
            catch (Exception ex)
            {
                string variableChecker = "";
                variableLogger.ForEach(x => variableChecker += x.Item1 + " = " + x.Item2 + "\n");
                NLogger.Error("SpawnTank\n" + ex.Message + "\n" + ex.StackTrace + "\n" + variableChecker);
            }
#endif
        }

        public void HitKick(ECSEntity playerEntity)
        {

        }

        public void RemoveTankFromBattle(ECSEntity playerEntity)
        {
            this.turretManager.RemoveTurret(playerEntity);
            UnityEngine.GameObject.Destroy(this.tankUI);
            UnityEngine.GameObject.Destroy(this.gameObject);
        }

        public void DestroyTank(ECSEntity playerEntity)
        {
#if AggressiveLog
            List<(string, object)> variableLogger = new List<(string, object)>();
            try
#endif
            {
                hullVisualController.SetupColormap(hullVisualController.DeadColormapResources);
                turretVisualController.SetupColormap(turretVisualController.DeadColormapResources);
                this.Hull.GetComponent<Rigidbody>().AddForceAtPosition(Vector3.up * DestroyUpDirection, this.Hull.transform.position);
                this.Hull.GetComponent<TankChassisManager>().TankMovable = false;
                this.Turret.GetComponent<TurretRotaion>().Movable = false;
                this.Hull.GetComponent<TankChassisManager>().StopTank = true;
                this.turretManager.DestroyTurret(playerEntity);
                this.deadTank = true;
                this.hullAudioSource.audioManager.FadeAll(new List<string>() { "audio_tank_explosion" });
                this.hullAudioSource.audioManager.PlayBlock(new List<string>() { "audio_tank_explosion" });
                this.tankExplosionShokWave.transform.parent.gameObject.SetActive(true);
                this.tankExplosion.transform.position = this.Turret.transform.position;
                this.tankExplosion.Play();
                this.tankExplosionSmoke.transform.position = this.Turret.transform.position;
                this.tankExplosionSmoke.Play();

                RaycastHit raycastHit;
                if (this.hullManager.chassisManager.isTankOnGround && Physics.Raycast(this.Hull.transform.position, Vector3.down, out raycastHit, Const.MaxUnityFloatValue, LayerMask.GetMask("ground"), QueryTriggerInteraction.Ignore))
                {
                    this.tankExplosionShokWave.transform.position = Vector3.MoveTowards(this.Hull.transform.position, raycastHit.point, Vector3.Distance(this.Hull.transform.position, raycastHit.point) * 0.85f);
                    this.tankExplosionShokWave.transform.rotation = this.Hull.transform.rotation;
                    this.tankExplosionShokWave.transform.Rotate(new Vector3(270f, 0, 0));
                    this.tankExplosionShokWave.Play();
                }

                
                hullVisualController.TankBoundsObject.SetActive(false);
                StartCoroutine("AwaitToHide");
            }
#if AggressiveLog
            catch (Exception ex)
            {
                string variableChecker = "";
                variableLogger.ForEach(x => variableChecker += x.Item1 + " = " + x.Item2 + "\n");
                NLogger.Error("DestroyTank\n" + ex.Message + "\n" + ex.StackTrace + "\n" + variableChecker);
            }
#endif
        }

        public IEnumerator AwaitToHide()
        {
            yield return new WaitForSeconds(2);
            this.gameObject.SetActive(false);
            this.tankExplosionShokWave.transform.parent.gameObject.SetActive(false);
        }

        public void RebuildTank(ECSEntity playerEntity)
        {
            var selectedEquip = playerEntity.GetComponent<UserBattleGarageDBComponent>(UserBattleGarageDBComponent.Id).battleEquipment;
            if(turretVisualController != null)
                turretVisualController.RemoveController();
            if (hullVisualController != null)
                hullVisualController.RemoveController();

            turretVisualController = ITurretVisualController.InitializeController(TurretModel, selectedEquip, false, this);
            turretVisualController.ownerManagerSpace = this;
            hullVisualController = IHullVisualController.InitializeController(HullModel, selectedEquip, false, this);
            hullVisualController.ownerManagerSpace = this;
            ITankVisualController.CombineTankParts(turretVisualController, hullVisualController);
            hullVisualController.parentTankManager.hullManager.Initialize(this, this.ManagerEntity);
            hullVisualController.parentTankManager.hullManager.RebuildTank(this.ManagerEntity);

            this.hullAudioSource.audioStorage.Clear();
            this.hullAudioSource.audioStorage.Add(this.HullResources.GetElement<AudioSourceSetting>("audio_engineidle").UpdateSettings("audio_engineidle", false, 1f));
            this.hullAudioSource.audioStorage.Add(this.HullResources.GetElement<AudioSourceSetting>("audio_move").UpdateSettings("audio_move", true, 1f));
            this.hullAudioSource.audioStorage.Add(this.HullResources.GetElement<AudioSourceSetting>("audio_move_start").UpdateSettings("audio_move_start", false, 1f));
            this.hullAudioSource.audioStorage.Add(this.HullResources.GetElement<AudioSourceSetting>("audio_engineidle_loop").UpdateSettings("audio_engineidle_loop", true, 1f));
            this.hullAudioSource.audioStorage.Add(this.HullResources.GetElement<AudioSourceSetting>("audio_tank_explosion").UpdateSettings("audio_tank_explosion", false, 1f));
            this.hullAudioSource.Build();
        }

        public void EnableGhostTankState()
        {
            hullVisualController.SetGhostMode(true);
            turretVisualController.SetGhostMode(true);
            TankBoundsObject.SetActive(false);
            Hull.layer = LayerMask.NameToLayer("GhostTank");
            hullManager.chassisManager.currentLayerMask = LayerMask.GetMask("ground");
            if(hullManager.chassisManager.chassisNode != null) //fix first spawn error
            {
                hullManager.chassisManager.chassisNode.track.LeftTrack.SetRaycastLayerMask(LayerMask.GetMask("ground"));
                hullManager.chassisManager.chassisNode.track.RightTrack.SetRaycastLayerMask(LayerMask.GetMask("ground"));
            }
            else
            {
                this.firstSpawn = true;
            }
            Ghost = true;
            checkGhost = true;
            this.deadTank = false;

        }

        public void DisableGhostTankState()
        {
            Ghost = false;
            hullGhostChecker.StartCheck();
        }

        public void DisableGhostTankAfterCheck()
        {
            checkGhost = false;
            hullVisualController.SetGhostMode(false);
            turretVisualController.SetGhostMode(false);
            TankBoundsObject.SetActive(true);
            Hull.layer = LayerMask.NameToLayer("Tank");
            hullManager.chassisManager.currentLayerMask = LayerMask.GetMask("ground", "TankBounds");
            hullManager.chassisManager.chassisNode.track.LeftTrack.SetRaycastLayerMask(LayerMask.GetMask("ground", "TankBounds"));
            hullManager.chassisManager.chassisNode.track.RightTrack.SetRaycastLayerMask(LayerMask.GetMask("ground", "TankBounds"));
        }
        public void HotRebuildTank(ECSEntity playerEntity)
        {
            turretManager.HotRebuildTank(playerEntity);
            hullManager.HotRebuildTank(playerEntity);
        }

        protected override void OnStartManager()
        {
            
        }

        protected override void OnAwakeManager()
        {
            
        }

        protected override void OnRemoveManager()
        {
            
        }

        protected override void OnActivateManager()
        {
            
        }

        protected override void OnDeactivateManager()
        {
            
        }

        public override void AddManager()
        {
            
        }
    }

}
#endif
