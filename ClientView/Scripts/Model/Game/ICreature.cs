#if UNITY
using SecuredSpace.ClientControl.Model;
using SecuredSpace.Battle.Tank;
using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;
using UTanksClient.ECS.Components.Battle;
using NECS.Harness.Model;
using static NECS.ECS.ECSCore.ComponentsDBComponent;
using UTanksClient.ECS.Components.Battle.AdditionalLogicComponents;

namespace SecuredSpace.Battle.Creatures
{
    public abstract class ICreature : IComponentManager
    {
        public long CreatureInstanceId;
        public long CreatureOwnerId;
        [HideInInspector]
        public TankManager ownerTankManager;
        public long DBOwner;

        public static ICreature Create(ICreatureComponent creatureComponent)
        {
            return null;
        }

        public virtual void UpdateCreatureState(ICreatureComponent creatureComponent, ComponentState state)
        {

        }
    }
}
#endif
