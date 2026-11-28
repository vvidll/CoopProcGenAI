using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Project.Scripts.NetworkingScripts
{
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkReadyUser : NetworkBehaviour
    {
        [SerializeField] Toggle toggle;

        NetworkUsersConnections networkUsersConnections;

        NetworkVariable<bool> networkToggle = new NetworkVariable<bool>
            (value: false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
            );

        /// <summary>
        /// if connected host or client, set references NetworkUsersConnections class
        /// </summary>
        public override void OnNetworkSpawn()
        {
            if (IsHost || IsClient && networkUsersConnections == null) 
                networkUsersConnections = FindAnyObjectByType<NetworkUsersConnections>();
            
        }

        public void IsOnChangedClickToggle(bool isOn)
        {
            IsOnValueChangedServerRpc(isOn);

            networkToggle.OnValueChanged += IsOnValueChangeHandler;

        }

        /// <summary>
        /// send to info everyone about ready player
        /// </summary>
        /// <param name="isOn"> for toggle isOn 
        /// <param name="rpcParams"> for Receive.SenderClientId -> send change is toggle "Ready" player
        /// !!! Important for correctly work "RpcParams" need attribute "[Rpc(SendTo.Everyone)]" !!!
        /// </param>
        [Rpc(SendTo.Everyone)]
        void IsOnValueChangedServerRpc(bool isOn, RpcParams rpcParams = default) 
        {
            ulong clientId = rpcParams.Receive.SenderClientId;

            // readyUsers this a Dictionary<ulong, bool>
            // readyUsers[Key] = Value
            networkUsersConnections.SetPlayerReady(clientId, toggle.isOn, isOn);

            toggle.isOn = isOn;
        }

        /// <summary>
        /// show everyone about info "Ready" for game
        /// </summary>
        /// <param name="previousIsOnValue"></param>
        /// <param name="nextIsOnValue"></param>
        void IsOnValueChangeHandler(bool previousIsOnValue, bool nextIsOnValue)
        {
            nextIsOnValue = toggle.isOn;

            networkToggle.Value = nextIsOnValue;
        }

        public override void OnNetworkDespawn()
        {
            networkToggle.OnValueChanged -= IsOnValueChangeHandler;
        }

    }
}