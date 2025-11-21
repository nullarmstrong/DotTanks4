using NECS.Harness.Model;
using SecuredSpace.ClientControl.Services;
using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace SecuredSpace.ClientControl.Services
{
    public partial class CameraService : IService
    {
        public static CameraService instance => IService.getInstance<CameraService>();
        public Camera3D nowMainCamera;

        public override void PostInitializeProcess()
        {
            //ResourcesService.instance.GetPrefab(PrefabID.PrefabsID.BattleCamera);
            //ResourcesService.instance.GetPrefab(PrefabID.PrefabsID.LobbyCamera);
        }

        public override void InitializeProcess()
        {

        }

        public override void OnDestroyReaction()
        {

        }
    }
}