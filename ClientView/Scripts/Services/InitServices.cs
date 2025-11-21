using NECS.ECS.ECSCore;
using NECS.Harness.Model;
using NECS.Harness.Services;
using SecuredSpace.ClientControl.Services;
using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using NECS.GameEngineAPI;

namespace SecuredSpace.ClientControl.Init
{
	public partial class InitServices : ProxyBehaviour
	{
		public override void Start()
		{
			//DontDestroyOnLoad(this);
			Defines.ServiceSetupLogging = true;
			Defines.ECSNetworkTypeLogging = true;
			//GodotRootStorage.globalRoot = this;
			IService.RegisterAllServices(new List<System.Type>(){typeof(NetworkPacketBuilderService)});
			GlobalProgramState.instance.ProgramType = GlobalProgramState.ProgramTypeEnum.Client;
			//GlobalProgramState.instance.persistentDataPath = Application.persistentDataPath;
			//GlobalProgramState.instance.streamingAssetsPath = Application.streamingAssetsPath;
			//ConstantService.instance.SetupConfigs(GlobalProgramState.instance.TechConfigDir);
			IService.OnInitializedAllServices += () =>
			{
				this.ExecuteInstruction(() =>
				{
					var scenePath = "res://ClientView/Scenes/Test/StressTest.tscn";
					var packedScene = ResourceLoader.Load<PackedScene>(scenePath);

					if (packedScene == null)
					{
						GD.PrintErr($"Failed to load scene at path: {scenePath}");
						return;
					}

					// Создание экземпляра сцены
					var newScene = packedScene.Instantiate();

					if (newScene == null)
					{
						GD.PrintErr($"Failed to instance scene at path: {scenePath}");
						return;
					}

					// Добавление новой сцены как дочернего узла к текущему узлу
					AddChild(newScene);
				});

			};
			IService.InitializeService(ManagerScope.instance);
			IService.InitializeAllServices();
			//ObjectPoolInit();
		}

		#if UNITY

		void ObjectPoolInit()
		{
			this.gameObject.AddComponent<EasyObjectPool>().ExternInit();
			EasyObjectPool.instance.AddPool(new PoolInfo
			{
				fixedSize = false,
				poolName = "PointLightSources",
				poolSize = 30,
				prefab = ResourcesService.instance.GetPrefab("PointLight")
			});
			EasyObjectPool.instance.AddPool(new PoolInfo
			{
				fixedSize = false,
				poolName = "ReflectionLightSources",
				poolSize = 30,
				prefab = ResourcesService.instance.GetPrefab("ReflectionProbeLight")
			});
		}
		#endif
	}
}
