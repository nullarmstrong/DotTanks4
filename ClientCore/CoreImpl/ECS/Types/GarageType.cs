using NECS.ECS.ECSCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTanksClient.ECS.Types
{
    [Serializable]
    public class TankPart : BaseCustomType
    {
        public string PathName;
        public List<Skin> Skins;
        public int Grade;
    }
    [Serializable]
    public class Turret : TankPart
    {

    }
    [Serializable]
    public class Hull : TankPart
    {

    }
    [Serializable]
    public class Skin : BaseCustomType
    {
        public string SkinPathName;
        public bool Equiped;
    }
    [Serializable]
    public class Colormap : BaseCustomType
    {
        public string PathName;
    }
    [Serializable]
    public class Module : BaseCustomType
    {
        public string PathName;
        public bool Equiped;
    }
    [Serializable]
    public class VisualizableEquipment : BaseCustomType
    {
        public List<Turret> Turrets;
        public List<Hull> Hulls;
        public List<Colormap> Colormaps;
    }
    [Serializable]
    public class SelectedEquipmentData : VisualizableEquipment
    {
        public List<Module> Modules;
    }
    [Serializable]
    public class Supply : BaseCustomType
    {
        public string PathName;
        public int Count;
    }
    [Serializable]
    public class ModuleWithTimeExpiration : BaseCustomType
    {
        public string PathName;
        public long TimeOfExpiration;
    }
    [Serializable]
    public class OtherObject : BaseCustomType
    {
        public string PathName;
        public int Count;
        public long TimeOfExpiration;
    }
    [Serializable]
    public class GarageData : VisualizableEquipment
    {
        public List<Module> Modules;
        public List<Supply> Supplies;
        public List<OtherObject> OtherObjects;
        public List<ModuleWithTimeExpiration> ModuleWithTimeExpiration;
    }
    [Serializable]
    public class WeaponKit : BaseCustomType
    {
        public string PathName;
    }
    [Serializable]
    public class GarageShopData : GarageData
    {
        public List<WeaponKit> WeaponKits;
    }
    [Serializable]
    public class DonateShopData : BaseCustomType
    {
        public List<OtherObject> DonateItem;
    }
}
