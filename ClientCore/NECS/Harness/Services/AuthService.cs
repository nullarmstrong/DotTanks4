using NECS.Core.Logging;
using NECS.ECS.DefaultObjects.ECSComponents;
using NECS.ECS.DefaultObjects.Events.ECSEvents;
using NECS.ECS.DefaultObjects.Events.LowLevelNetEvent.Auth;
using NECS.ECS.ECSCore;
using NECS.Harness.Model;
using NECS.Network.NetworkModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NECS.Harness.Services
{
    public
#if GODOT4_0_OR_GREATER
    partial
#endif
    class AuthService : IService
    {
        public Func<UserDataRowBase, ECSEntity> AuthorizationRealization = null;
        public Func<ClientRegistrationEvent, UserDataRowBase> SetupAuthorizationRealization = null;
        private static AuthService cacheInstance;
        #region client
        public string LastSendedUsername;
        public string LastSendedPassword;
        #endregion
        public static AuthService instance
        {
            get
            {
                if (cacheInstance == null)
                    cacheInstance = SGT.Get<AuthService>();
                return cacheInstance;
            }
        }
        public ConcurrentDictionary<SocketAdapter, ECSEntity> SocketToEntity = new ConcurrentDictionary<SocketAdapter, ECSEntity>();
        public ConcurrentDictionary<ECSEntity, SocketAdapter> EntityToSocket = new ConcurrentDictionary<ECSEntity, SocketAdapter>();

        public void AuthProcess(ClientAuthEvent clientAuthEvent)
        {
            
        }

        public void RegistrationProcess(ClientRegistrationEvent clientAuthEvent)
        {
            
        }

        private void AuthorizationProcess(UserDataRowBase userData, SocketAdapter socketAdapter)
        {
            var entity = SocketToEntity.Values.Where(x => x.GetComponent<UsernameComponent>().Username == userData.Username).FirstOrDefault();
            var userLogged = new UserLoggedEvent();
            if(entity == null)
            {
                entity = AuthorizationRealization(userData);
                entity.AddComponentSilent(new SocketComponent() { Socket = socketAdapter  });
                SocketToEntity[socketAdapter] = entity;
                EntityToSocket[entity] = socketAdapter;
                ManagerScope.instance.entityManager.OnAddNewEntity(entity);
                userLogged.userRelogin = false;
            }
            else
            {
                var oldsocket = entity.GetComponent<SocketComponent>().Socket;
                SocketToEntity[socketAdapter] = entity;
                EntityToSocket[entity] = socketAdapter;
                SocketToEntity.Remove(oldsocket, out _);
                entity.GetComponent<SocketComponent>().Socket = socketAdapter;
                userLogged.userRelogin = true;
            }
            userLogged.Username = userData.Username;
            userLogged.userEntity = entity;
            userLogged.userEntityId = entity.instanceId;
            ManagerScope.instance.eventManager.OnEventAdd(userLogged);
        }

        public override void InitializeProcess()
        {
            
        }

        public override void OnDestroyReaction()
        {
            
        }

        public override void PostInitializeProcess()
        {
            
        }
    }
}
