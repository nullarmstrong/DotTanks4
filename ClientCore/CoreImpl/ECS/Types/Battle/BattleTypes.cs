#if UNITY
using NECS.ECS.ECSCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UTanksClient.ECS.Components.Battle;

namespace UTanksClient.ECS.Types.Battle
{
    [System.Serializable]
    public class BattleTypes : BaseCustomType
    {
        public static Dictionary<string, Type> Modes = new Dictionary<string, Type>
        {
            {"dm",  typeof(DMComponent)},
            {"dom",  typeof(DOMComponent)},
            {"tdm",  typeof(TDMComponent)},
            {"ctf",  typeof(CTFComponent)}
        };
    }
}
#endif