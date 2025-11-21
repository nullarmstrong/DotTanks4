using NECS.ECS.ECSCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTanksClient.ECS.Types.Battle
{
    [Serializable]
    public class BattleSimpleInfo : BaseCustomType
    {
        public long BattleEntityId;
        public float BattleRoundFund;
        public double TimeRemain;
        public Dictionary<long, Command> Commands = new Dictionary<long, Command>();
    }
    [Serializable]
    public class Command : BaseCustomType
    {
        public string TeamColor;
        public int GoalScore;
        public Dictionary<long, CommandPlayers> commandPlayers = new Dictionary<long, CommandPlayers>();
    }
    [Serializable]
    public class CommandPlayers : BaseCustomType
    {
        public int Place;
        public int Rank;
        public string Username;
        public long EntityId;
        public int Score;
        public int Killed;
        public int Death;
        public int Crystals;
    }
}
