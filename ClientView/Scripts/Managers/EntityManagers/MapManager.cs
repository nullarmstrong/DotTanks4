#if GODOT && !GODOT4
using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Xml;
using Godot;
using System.Linq;
using System.Globalization;
using System.IO;
using UTanksClient.ECS.Types.Battle;
//using SecuredSpace.Effects;
//using SecuredSpace.UnityExtend;
//using SecuredSpace.Settings;
using UTanksClient;
//using UTanksClient.ECS.Components.Battle;
using NECS.Harness.Services;
using NECS;
//using SecuredSpace.ClientControl.Model;
//using SecuredSpace.Battle;
//using UTanksClient.ECS.Components;
using NECS.ECS.ECSCore;
//using SecuredSpace.ClientControl.Services;
//using SecuredSpace.AudioManager.Settings;
//using SecuredSpace.Effects.Lighting;
//using SecuredSpace.Settings.SettingsObject;
using NECS.Harness.Model;
using Newtonsoft.Json;

namespace SecuredSpace.ClientControl.Managers
{
    namespace PropLibrary
    {
        [XmlRoot(ElementName = "texture")]
        public class Texture
        {
            [XmlAttribute(AttributeName = "name")]
            public string Name { get; set; }
            [XmlAttribute(AttributeName = "diffuse-map")]
            public string Diffusemap { get; set; }
        }

        [XmlRoot(ElementName = "mesh")]
        public class Mesh
        {
            [XmlElement(ElementName = "texture")]
            public List<Texture> Texture { get; set; }
            [XmlAttribute(AttributeName = "file")]
            public string File { get; set; }
        }

        [XmlRoot(ElementName = "prop")]
        public class Prop
        {
            [XmlElement(ElementName = "mesh")]
            public Mesh Mesh { get; set; }
            [XmlAttribute(AttributeName = "name")]
            public string Name { get; set; }
        }

        [XmlRoot(ElementName = "prop-group")]
        public class Propgroup
        {
            [XmlElement(ElementName = "prop")]
            public List<Prop> Prop { get; set; }
            [XmlAttribute(AttributeName = "name")]
            public string Name { get; set; }
        }

        [XmlRoot(ElementName = "library")]
        public class Library
        {
            [XmlElement(ElementName = "prop-group")]
            public List<Propgroup> Propgroup { get; set; }
            [XmlAttribute(AttributeName = "name")]
            public string Name { get; set; }
        }

        public class LibraryProps
        {
            public static Library LibraryPropsLoader(byte[] xmlFile)
            {
                MemoryStream assetStream = new MemoryStream(xmlFile);
                XmlSerializer ser = new XmlSerializer(typeof(Library));
                using (XmlReader reader = XmlReader.Create(assetStream))
                {
                    return (Library)ser.Deserialize(reader);
                }
            }

            public static string[] ExtractTextureFile(Library library, string Name, string TextureName)
            {
                string[] ReturnString;
                try
                {
                    var mesh = library.Propgroup.Where(x => x.Prop.Where(y => y.Name == Name).ToList().Count != 0).ToList()[0].Prop.Where(x => x.Name == Name).ToList()[0].Mesh;
                    try
                    {
                        var textureName = mesh.Texture.Where(x => x.Name == TextureName).ToList()[0].Diffusemap;
                        return new string[] { mesh.File, textureName };
                    }
                    catch (Exception ex)
                    {
                        return new string[] { mesh.File };
                    }
                }
                catch (Exception ex)
                {
                    return new string[] { "NOTFINDRESOURCE" }; ;
                }
            }
        }

    }


    public partial class MapManager : IEntityManager
    {
        public Map map;
        //public BattleManager battleManager => EntityGroupManagersStorageService.instance.GetGroupManager<BattleManager, ECSEntity>(this.ConnectPoint);
        public Node Untextured, Textured;
        public Node MapModelSpace;
        public Node MapGlobalLightingSpace;
        public Node MapLocalLightingSpace;
        public Node MapInteractableSpace;
        public Node MapGameElementsSpace;
        public Node MapMarksSpace;
        public Node MapTracesSpace;
        public Node PlayersSpace;
        public Node DropSpace;
        public Node EffectSpace;
        public Node CreatureSpace;
        [Export]
        public bool TestMode = false;
        [Export]
        public string TestSkyboxName = "Winter";
        [Export]
        public string TestMapVersion = "new";
        [Export]
        public bool grassEnable = false;

        //public AudioAnchor Audio;

        [Export]
        public int MapTime = 0;
        [Export]
        public Color GlobalLightColor;
        [Export]
        public Quaternion GlobalLightRotation;
        [Export]
        public string WeatherMode;
        [Export]
        public bool MapLoaded = false;

        public static float MinX = 0f;
        public static float MaxX = 0f;
        public static float MinY = 0f;
        public static float MaxY = 0f;
        public static float MinZ = 0f;
        public static float MaxZ = 0f;
        private int renderSpeed = 40;

        public Godot.Collections.Dictionary<string, Material> propMaterials = new Godot.Collections.Dictionary<string, Material>();

        public override void ActivateManager()
        {
            base.ActivateManager();
        }
        protected override void OnStartManager()
        {
            if(TestMode)
            {
                Loader("res://StreamingAssets/GameData/Config/Maps/" + "Silence_old_winter" + ".xml");
                //ClientInitService.instance.gameSettings = new GameSettings();
                //ClientInitService.instance.gameSettings.EnableShadow = true;
                //ClientInitService.instance.gameSettings.DeepShadows = true;
            }
        }

        private string ResourcesBasePath = "res://Resources/Battle/Landscape_";

        protected override void OnActivateManager()
        {
            
                
        }

        // public void LoadMap(BattleComponent battleComponent)
        // {
        //     MapLoaded = false;
        //     MapTime = battleComponent.TimeMode;
        //     WeatherMode = battleComponent.WeatherMode;
        //     //StartCoroutine(Loader(battleComponent.MapPath));
        //     Loader(battleComponent.MapPath);
        //     //LoadStaticMap(battleComponent);
        //     //LightSetup();
        //     //UpdateTime();
        // }

        // private void LoadStaticMap(BattleComponent battleComponent)
        // {
        //     if(battleComponent.MapModel != "")
        //         Instantiate(ResourcesService.instance.GameAssets.GetDirectory(battleComponent.MapConfigPath).GetChildFSObject(battleComponent.MapModel).GetContent<GameObject>(), this.MapModelSpace.transform);
        // }

        // private void LightSetup()
        // {
        //     var globalLight = new GameObject("GlobalLight");
        //     globalLight.transform.SetParent(MapGlobalLightingSpace.transform);
        //     var lightAnchor = globalLight.AddComponent<LightAnchor>();
        //     var light = globalLight.AddComponent<Light>();
        //     light.type = LightType.Directional;
        //     var ilight = globalLight.AddComponent<GlobalDirectionalLight>();
        //     lightAnchor.GlobalMapLight = true;
        //     lightAnchor.lights.Add(ilight);
        //     lightAnchor.ownerManagerSpace = this;
        //     ilight.ownerManagerSpace = this;

        //     lightAnchor.DirectRegisterObject();
        //     lightAnchor.UpdateObject();
        // }

        // public void UpdateTime()
        // {
        //     var dayTimeConfig = ConstantService.instance.GetByConfigPath(@"battle\mapsettings\daytime");
        //     int rangeStart = 0;
        //     int rangeEnd = 0;
        //     foreach (var dayTime in dayTimeConfig.Deserialized["dayTimeVariants"])
        //     {
        //         if (dayTime["time"].ToObject<int>() == MapTime)
        //         {
        //             rangeEnd = rangeStart;
        //             break;
        //         }
        //         if (dayTime["time"].ToObject<int>() > MapTime)
        //         {
        //             rangeEnd = rangeStart;
        //             rangeStart--;
        //             break;
        //         }
        //         rangeStart++;
        //     }
        //     if(rangeEnd != rangeStart)
        //     {
        //         var startTime = dayTimeConfig.Deserialized["dayTimeVariants"][rangeStart];
        //         var endTime = dayTimeConfig.Deserialized["dayTimeVariants"][rangeEnd];
        //         var coef = Convert.ToSingle(MapTime - startTime["time"].ToObject<int>()) / Convert.ToSingle(endTime["time"].ToObject<int>() - startTime["time"].ToObject<int>());

        //         GlobalLightColor = Color.Lerp(ColorEx.ToColor(Convert.ToInt32(startTime["globalLight"].ToString(),16)), ColorEx.ToColor(Convert.ToInt32(endTime["globalLight"].ToString(), 16)), coef);
        //         RenderSettings.ambientLight = Color.Lerp(ColorEx.ToColor(Convert.ToInt32(startTime["globalAmbient"].ToString(), 16)), ColorEx.ToColor(Convert.ToInt32(endTime["globalAmbient"].ToString(), 16)), coef);
        //         var splitStart = startTime["globalLightRotation"].ToString().Split(';');
        //         Vector3 startGlobalRot = new Vector3(float.Parse(splitStart[0], CultureInfo.InvariantCulture), float.Parse(splitStart[1], CultureInfo.InvariantCulture), float.Parse(splitStart[2], CultureInfo.InvariantCulture));
        //         var splitEnd = endTime["globalLightRotation"].ToString().Split(';');
        //         Vector3 endGlobalRot = new Vector3(float.Parse(splitEnd[0], CultureInfo.InvariantCulture), float.Parse(splitEnd[1], CultureInfo.InvariantCulture), float.Parse(splitEnd[2], CultureInfo.InvariantCulture));
        //         GlobalLightRotation = Quaternion.Euler(Vector3.Lerp(startGlobalRot, endGlobalRot, coef));
        //         ClientInitService.instance.anchorHandler.UpdateAnchors<LightAnchor>((anchor) => true);
        //     }
        //     else
        //     {
        //         var startTime = dayTimeConfig.Deserialized["dayTimeVariants"][rangeStart];
        //         GlobalLightColor = ColorEx.ToColor(Convert.ToInt32(startTime["globalLight"].ToString(), 16));
        //         RenderSettings.ambientLight = ColorEx.ToColor(Convert.ToInt32(startTime["globalAmbient"].ToString(), 16));
        //         var splitStart = startTime["globalLightRotation"].ToString().Split(';');
        //         Vector3 startGlobalRot = new Vector3(float.Parse(splitStart[0], CultureInfo.InvariantCulture), float.Parse(splitStart[1], CultureInfo.InvariantCulture), float.Parse(splitStart[2], CultureInfo.InvariantCulture));
        //         GlobalLightRotation = Quaternion.Euler(startGlobalRot);
        //         ClientInitService.instance.anchorHandler.UpdateAnchors<LightAnchor>((anchor) => true);
        //     }
        // }

        public void Loader(string MapPath)
        {
            MinX = 0f;
            MaxX = 0f;
            MinY = 0f;
            MaxY = 0f;
            MinZ = 0f;
            MaxZ = 0f;
            Untextured = new Node();
            Textured = new Node();
            this.AddChild(Untextured);
            this.AddChild(Textured);
            //yield return new WaitForEndOfFrame();
            //var RealPath = MapPath.Contains(Application.streamingAssetsPath) ? MapPath : Path.Combine(GlobalProgramState.instance.TechConfigDir, MapPath.Replace("/", GlobalProgramState.instance.PathSystemSeparator).Replace("/", GlobalProgramState.instance.PathSystemSeparator));
            
            var RealPath = MapPath;
            XmlSerializer ser = new XmlSerializer(typeof(Map));
            
            using (XmlReader reader = XmlReader.Create(new StringReader(GodotExtensions.ReadAllText(RealPath))))
            {
                map = (Map)ser.Deserialize(reader);
            }
            UTanksClient.ECS.Types.Lobby.MapValue selectedMap = null;
            if (TestMode)
            {
                selectedMap = new UTanksClient.ECS.Types.Lobby.MapValue();
                selectedMap.SkyboxName = TestSkyboxName;
                selectedMap.MapVersion = TestMapVersion;
            }
            // else
            //     selectedMap = GlobalGameDataConfig.SelectableMap.selectableMaps.GameMaps.Select(x => x.Maps.Where(x2 => x2.Path == MapPath)).Where(x => x.Count() > 0).ToList()[0].ToList()[0];
            Dictionary<string, PropLibrary.Library> loadedLibraryes = new Dictionary<string, PropLibrary.Library>();
            Dictionary<string, Material> batchedMaterial = new Dictionary<string, Material>();
            Dictionary<string, MultiMesh> batchedMesh = new Dictionary<string, MultiMesh>();
            int renderer_count = 0;
            foreach (Prop prop in map.Staticgeometry.Prop)
            {
                bool findedTexture = false;
                PropLibrary.Library library;
                if (!loadedLibraryes.TryGetValue(prop.LibraryName, out library))
                {
                    var libraryNormalName = "";
                    if(prop.LibraryName.IndexOf(" ") != -1)
                    libraryNormalName = $"{prop.LibraryName.Substring(0, prop.LibraryName.IndexOf(" "))}{(prop.LibraryName.Substring(prop.LibraryName.IndexOf(" ") + 1, 1)).ToUpperInvariant()}{prop.LibraryName.Substring(prop.LibraryName.IndexOf(" ") + 2)}";
                    else
                    libraryNormalName = prop.LibraryName;
                    var libraryExpo = PropLibrary.LibraryProps.LibraryPropsLoader(GodotExtensions.ReadAllBytes(ResourcesBasePath + selectedMap.MapVersion + $"/{libraryNormalName}/library.xml"));
                    loadedLibraryes.Add(prop.LibraryName, libraryExpo);
                    library = loadedLibraryes[prop.LibraryName];
                }
                else
                    library = loadedLibraryes[prop.LibraryName];
                var position = prop.Position;

                var PropName = (prop.Texturename == "" ? prop.Name : prop.Texturename).ToLower().Replace(" ", "_");

                var PropData = PropLibrary.LibraryProps.ExtractTextureFile(library, prop.Name, prop.Texturename).Select(x => x.Replace(".3ds", ".fbx").Replace(".3DS", ".fbx").Replace(".3dS", ".fbx").Replace(".3Ds", ".fbx")).ToArray();
                List<Resource> resources = new List<Resource>();

                string propFind = "";
                bool textFind = false;
                bool alreadyBatched = false;
                string batchpass = "";
                for (int i = 0; i < PropData.Length; i++)
                {
                    if(PropData[i].ToLowerInvariant() == "notfindresource")
                    {
                        continue;
                    }
                    if (PropData[i].EndsWith(".fbx"))
                    {
                        var mesh = ResourceLoader.Load<PackedScene>(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[i].ToLowerInvariant()}");
                        resources.Add(mesh);
                        propFind = ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[i].ToLowerInvariant()}";
                    }
                    else
                    {
                        resources.Add(ResourceLoader.Load<Texture>(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[i].ToLowerInvariant()}"));
                        textFind = true;
                    }
                }
                if (propFind != "" && !textFind)
                {
                    if(propFind.IndexOf("brok") != -1)
                    {

                    }
                    if (ResourceLoader.Exists(propFind.Replace(".fbx", ".jpg")))
                        resources.Add(ResourceLoader.Load<Texture>(propFind.Replace(".fbx", ".jpg")));
                    else if (ResourceLoader.Exists(propFind.Replace(".fbx", ".png")))
                        resources.Add(ResourceLoader.Load<Texture>(propFind.Replace(".fbx", ".png")));
                    else if (ResourceLoader.Exists(propFind.Replace(".fbx", ".jpg").Replace("_", "").Replace("res://Resources/Battle/Landscape", "res://Resources/Battle/Landscape_")))
                        resources.Add(ResourceLoader.Load<Texture>(propFind.Replace(".fbx", ".jpg").Replace("_", "").Replace("res://Resources/Battle/Landscape", "res://Resources/Battle/Landscape_")));
                    else if (ResourceLoader.Exists(propFind.Replace(".fbx", ".png").Replace("_", "").Replace("res://Resources/Battle/Landscape", "res://Resources/Battle/Landscape_")))
                        resources.Add(ResourceLoader.Load<Texture>(propFind.Replace(".fbx", ".png").Replace("_", "").Replace("res://Resources/Battle/Landscape", "res://Resources/Battle/Landscape_")));
                }
                var mapMaterial = ResourceLoader.Load<Material>("res://ClientView/GameAssets/Battle/MapLandscape/BuildableMap/Materials/BuildableMapDefaultMaterial.tres");
                // if (PropData.Length == 1)
                // {
                //     //var image = new Image();
                //     //image.Load(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[0]}");


                // }
                // else
                // {
                //     var list = new List<Resource>();
                //     PackedScene mesh = ResourceLoader.Load<PackedScene>(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[0]}");
                //     var texture = ResourceLoader.Load<Texture>(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[1]}");
                //     //var meshs = Resources.LoadAll().ToList();
                //     //var textures = Resources.LoadAll().ToList();
                //     // var resources2 = new UnityEngine.Object[meshs.Count + textures.Count];
                //     // meshs.CopyTo(resources2, 0);
                //     // textures.CopyTo(resources2, meshs.Count);
                //     // resources = resources2.ToList();
                //     resources = new List<Resource>(){ mesh, texture };
                // }

                Node replacer = null;
                if (!TestMode && false)
                {
                    resources.Clear();
                    // resources.Add(replacer);
                    // resources.Add(replacer.GetComponent<MeshRenderer>().sharedMaterial.mainTexture);
                }

                // if (library.Name.ToLower().IndexOf("bush") != -1 ||//for new
                //     library.Name.ToLower().IndexOf("sprite") != -1)//for old
                // {
                //     var spriteScale = selectedMap.MapVersion == "new" ? 0.75f : 2.5f;

                //     var bushSprite = ResourceLoader.Load<Image>(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropName.Replace("_", "")}");
                //     var billboardBush = Instantiate(ResourcesService.instance.GetPrefab("billboardSprite"), this.MapModelSpace.transform);
                //     billboardBush.GetComponent<AnimationScript>().enabled = false;
                //     billboardBush.GetComponent<SpriteRenderer>().enabled = false;
                //     billboardBush.GetComponent<AnimationScript>().SpriteScaler = spriteScale;
                //     var spriteGameObject = new GameObject();
                //     spriteGameObject.transform.SetParent(billboardBush.transform);
                //     var spriteRender = spriteGameObject.AddComponent<SpriteRenderer>();
                //     spriteRender.sprite = SecuredSpace.UnityExtend.SpriteExtensions.TextureToSprite(bushSprite[0] as Texture2D);
                //     spriteRender.material.shader = Shader.Find("Sprites/Diffuse");
                //     billboardBush.transform.localScale = new Vector3(spriteScale, spriteScale, spriteScale);
                //     spriteGameObject.transform.localPosition = new Vector3(spriteRender.sprite.bounds.size.x * 0.5f * -1, 0f, 0f);
                //     resources.Add(billboardBush);

                // }

                if (resources.Count == 0 && library.Name != "Bush")
                {

                    
                }
                Node3D mapObject = null;
                MeshInstance3D render = null;
                var newRes = new List<Resource>();
                resources.Where(x => x is PackedScene).ToList().ForEach(x => newRes.Add(x));
                resources.Where(x => x is StreamTexture).ToList().ForEach(x => newRes.Add(x));
                //PropAnchor propAnchor = null;
                for (int i = 0; i < resources.Count; i++)
                {
                    
                    if (resources[i] != null && resources[i] is PackedScene && mapObject == null)
                    {
                        var ZRotation = RadToDeg(float.Parse(prop.Rotation.Z, CultureInfo.InvariantCulture)) - 180;
                        mapObject = (resources[i] as PackedScene).Instantiate<Node3D>() ;

                        render = mapObject.GetChild(0).GetChild(0).GetChild(0) as MeshInstance3D;

                        render.Position = new Vector3(float.Parse(prop.Position.X, CultureInfo.InvariantCulture) * 0.007f * -1, float.Parse(prop.Position.Z, CultureInfo.InvariantCulture) * 0.007f, float.Parse(prop.Position.Y, CultureInfo.InvariantCulture) * 0.007f);
                        render.RotationDegrees = new Vector3(
                            RadToDeg(float.Parse(prop.Rotation.X, CultureInfo.InvariantCulture)),
                            RadToDeg(float.Parse(prop.Rotation.Z, CultureInfo.InvariantCulture)) - 180,
                            RadToDeg(float.Parse(prop.Rotation.Y, CultureInfo.InvariantCulture))
                        );
                        var rotrender = Quaternion.FromEuler(render.Rotation);
                        var newRotRender = new Quaternion(){
                            X = rotrender.X * -1f,
                            Y = rotrender.Y,
                            Z = rotrender.Z,
                            W = rotrender.W * -1f
                        };
                        render.Rotation = newRotRender.GetEuler();
                        render.Scale = new Vector3(-1f, 1f, 1f);
                        //mapObject = (GameObject)Instantiate(,  * Const.ResizeResourceConst, (Quaternion.Euler(RadToDeg(float.Parse(prop.Rotation.X, CultureInfo.InvariantCulture)), ZRotation, RadToDeg(float.Parse(prop.Rotation.Y, CultureInfo.InvariantCulture)))), MapModelSpace.transform);
                        //mapObject.tag = "Ground";

                        

                        if (render == null)
                        {
                            continue;
                        }
                        // mapObject.AddComponent<MeshCollider>();
                        var collisionStorage = new CollisionShape3D();
                        //collisionStorage.Shape = render.Mesh.CreateConvexShape();
                        render.AddChild(collisionStorage);
                        render.CastShadow = GeometryInstance3D.ShadowCastingSetting.On;
                        ////////////////////////////////////////render.UseInBakedLight = true;
                        ////////////////////////////////////////render.GenerateLightmap = true;

                        if (!batchedMesh.ContainsKey(propFind))
                        {
                            batchpass = propFind;
                        }
                        else
                        {
                            alreadyBatched = true;
                            batchpass = propFind;
                        }

                        // var texture = mapObject.GetComponent<MeshRenderer>().material.GetTexture("_MainTex");
                        // if (!TestMode && this.WeatherMode == "rain")
                        // {
                        //     mapObject.GetComponent<MeshRenderer>().material = propMaterials["StandartPropRain"];
                        // }
                        // else
                        //     mapObject.GetComponent<MeshRenderer>().material = propMaterials["StandartProp"];
                        // mapObject.GetComponent<MeshRenderer>().material.SetTexture("_AlbedoMap", texture);
                        // mapObject.GetComponent<MeshRenderer>().material.SetTexture("_MainTex", texture);


                        // mapObject.GetComponent<MeshRenderer>().lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                        // mapObject.GetComponent<MeshRenderer>().reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;

                        // mapObject.transform.localScale *= 1.001f;
                        // mapObject.isStatic = true;

                        if (resources.Count > 1)
                        {

                        }
                    }
                    else if (resources[i] != null && render != null && resources[i].GetType() == typeof(StreamTexture))
                    {
                        try
                        {
                            if(!batchedMesh.ContainsKey(propFind + resources[i].ResourcePath))
                            {
                                render.SetSurfaceMaterial(0, mapMaterial.Duplicate(true) as Material);
                                render.GetSurfaceMaterial(0).Set("albedo_texture", resources[i]);
                                batchpass = propFind + resources[i].ResourcePath;
                            }
                            else
                            {
                                alreadyBatched = true;
                                batchpass = propFind + resources[i].ResourcePath;
                                //render.SetSurfaceMaterial(0, batchedMaterial[propFind + resources[i].ResourcePath]);
                            }
                            findedTexture = true;
                        }
                        catch
                        {
                            
                            
                        }

                    }
                    else
                    {
                        //check
                    }
                }
                // if (mapObject != null)
                // {
                //     propAnchor = mapObject.AddComponent<PropAnchor>();
                //     mapObject.AddComponent<GlobalSnowEffect.GlobalSnowCollisionDetector>();

                // }
                // if (grassEnable && this.WeatherMode != "snowfall" && this.WeatherMode != "cloudinessnowfall")
                // {
                //     if (prop.LibraryName.Replace(" ", "") == "GrassTiles" || (prop.LibraryName.Replace(" ", "") == "LandTiles" && (mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("grass") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("dirt") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("ground") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("sand") != -1)) || (prop.LibraryName.Replace(" ", "") == "LandRocks" && (mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("rise") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("dirt") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("ground") != -1 || mapObject.GetComponent<MeshRenderer>().material.mainTexture.name.IndexOf("sand") != -1)))
                //     {
                //         mapObject.GetComponent<MeshRenderer>().sharedMaterials = new Material[] { mapObject.GetComponent<MeshRenderer>().sharedMaterial, propMaterials["Grass"] };   
                //         var grasstessel = mapObject.AddComponent<GrassTesselation>();
                //         propAnchor.GrassProp = true;
                //         grasstessel.grassMaterial = mapObject.GetComponent<MeshRenderer>().materials[1];
                //         grasstessel.GrassEnabled = ClientInitService.instance.gameSettings.Grass;
                //     }
                // }

                // if (mapObject != null && mapObject.GetComponent<MeshFilter>() != null)
                // {
                //     mapObject.GetComponent<MeshRenderer>().sharedMaterials.ForEach(x => propAnchor.PropMaterials.Add(x.shader.name, x));
                //     var objPositionMinimal = mapObject.transform.position - mapObject.GetComponent<MeshFilter>().mesh.bounds.size * 2;
                //     var objPositionMaximal = mapObject.transform.position + mapObject.GetComponent<MeshFilter>().mesh.bounds.size * 2;
                //     if (objPositionMaximal.x > MaxX)
                //         MaxX = objPositionMaximal.x;
                //     if (objPositionMinimal.x < MinX)
                //         MinX = objPositionMinimal.x;
                //     if (objPositionMaximal.y > MaxY)
                //         MaxY = objPositionMaximal.y;
                //     if (objPositionMinimal.y < MinY)
                //         MinY = objPositionMinimal.y;
                //     if (objPositionMaximal.z > MaxZ)
                //         MaxZ = objPositionMaximal.z;
                //     if (objPositionMinimal.z < MinZ)
                //         MinZ = objPositionMinimal.z;
                // }
                    
                
                if (render != null)
                {
                    // MultiMeshInstance multirender = null;
                    // if(!alreadyBatched)
                    // {
                    //     var multimeshStorage = new MultiMesh();
                    //     multimeshStorage.Mesh = render.Mesh;
                    //     //multimeshStorage.ma
                    //     //multimeshStorage.InstanceCount = 1;
                    //     //multimeshStorage.SetInstanceTransform((int)MultiMesh.TransformFormatEnum.Transform3d);
                    //     multirender = new MultiMeshInstance();
                    //     //multimeshStorage.Mesh.SurfaceSetMaterial(0, render.GetSurfaceMaterial(0));
                    //     multirender.Multimesh = multimeshStorage;
                    //     batchedMesh.Add(batchpass, multimeshStorage);
                    //     //this.AddChild(multimeshStorage);
                    //     //multirender.(0, batchedMaterial[batchpass]);
                    // }
                    // else
                    // {
                    //     multirender = new MultiMeshInstance();
                    //     var multimeshStorage = batchedMesh[batchpass];
                    //     //multimeshStorage.InstanceCount++;
                    //     multirender.Multimesh = multimeshStorage;
                    //     //multimeshStorage.ins
                    // }
                    // multirender.Position = render.Position;
                    // multirender.Rotation = render.Rotation;
                    // multirender.Scale = render.Scale;
                    //render = render.Duplicate() as MeshInstance;
                    if(findedTexture)
                    {
                        this.Textured.AddChild(render.Duplicate());
                    }
                    else
                    {
                        this.Untextured.AddChild(render.Duplicate());
                        for (int i = 0; i < PropData.Length; i++)
                            GD.Print(ResourcesBasePath + selectedMap.MapVersion + $"/{prop.LibraryName.Replace(" ", "")}/{PropData[i].ToLowerInvariant()}");
                    }
                    
                    mapObject.QueueFree();
                    mapObject.Dispose();
                    //this.AddChild(mapObject);
                }
                else
                {
                    
                }
                renderer_count++;
                if(renderer_count == renderSpeed)
                {
                    //yield return new WaitForFixedUpdate();
                    renderer_count = 0;
                }
            }


            var baker = new BakedLightmap();
            this.AddChild(baker);
            baker.Bake(this);
            
            // if(!TestMode)
            // {
            //     BattleManager.SkyboxMaterial = ResourcesService.instance.GameAssets.GetDirectory($"maps/skybox/{selectedMap.SkyboxName}").FillChildContentToItem().GetElement<Material>("skybox");
            //     if(ClientInitService.instance.gameSettings.ShowSkybox)
            //         RenderSettings.skybox = BattleManager.SkyboxMaterial;
            //     var audio = this.GetComponent<AudioAnchor>();
            //     audio.audioStorage.Add(ResourcesService.instance.GameAssets.GetDirectory($"maps/sound").FillChildContentToItem().GetElement<AudioSourceSetting>(selectedMap.AudioName));
            //     audio.audioStorage[0].loop = true;
            //     audio.Build();
            //     audio.audioManager.PlayWithSettings(audio.audioStorage[0].soundName, 0f);

                
            // }
            
            CombineMap();
            MapLoaded = true;
        }

        private float RadToDeg(float rad)
        {
            return ((Mathf.Rad2Deg(rad)) > 360 ? 360 - ((Mathf.Rad2Deg(rad)) - 360) : 360 - (Mathf.Rad2Deg(rad)));
        }
        //List<CustomRenderTexture> UpdateTexturesList = new List<CustomRenderTexture>();
        

        // protected override void UpdateManager()
        // {
        //     UpdateTexturesList.ForEach(x =>
        //     {
        //         x.Initialize();
        //         x.Update();
        //     });
        // }

        public void CombineMap()
        {
            //StaticBatchingUtility.Combine(MapModelSpace);
        }

        public static bool CheckBoundsPositon(Vector3 position)
        {
            bool result = true;
            if (position.x > MaxX)
                result = false;
            if (position.x < MinX)
                result = false;
            if (position.y > MaxY)
                result = false;
            if (position.y < MinY)
                result = false;
            if (position.z > MaxZ)
                result = false;
            if (position.z < MinZ)
                result = false;
            return result;
        }
        // public void ClearMap()
        // {
        //     for (int i = 0; i < this.transform.childCount; i++)
        //     {
        //         UnityEngine.GameObject.Destroy(this.transform.GetChild(i).gameObject);
        //     }
        //     this.gameObject.transform.localScale = new Vector3(1, 1, 1);
        //     UpdateTexturesList.Clear();
        //     UnityEngine.GameObject.Destroy(this.gameObject);
        // }

/////////////////////////////

        // Texture2D duplicateTexture(Texture2D source)
        // {
        //     RenderTexture renderTex = RenderTexture.GetTemporary(
        //                 source.width,
        //                 source.height,
        //                 0,
        //                 RenderTextureFormat.Default,
        //                 RenderTextureReadWrite.Linear);

        //     Graphics.Blit(source, renderTex);
        //     RenderTexture previous = RenderTexture.active;
        //     RenderTexture.active = renderTex;
        //     Texture2D readableText = new Texture2D(source.width, source.height);
        //     readableText.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
        //     readableText.Apply();
        //     RenderTexture.active = previous;
        //     RenderTexture.ReleaseTemporary(renderTex);
        //     return readableText;
        // }


        protected override void OnAwakeManager()
        {
            
        }

        protected override void OnRemoveManager()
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