using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.NetworkingScripts
{
    [RequireComponent(typeof(NetworkObject))] // for NetworkBehaviour
    public class NetworkUsersConnections : NetworkBehaviour
    {
        [SerializeField] public Dictionary<ulong, bool> readyUsers;

        public Transform[] pointsConnectionsUsers;

        [SerializeField] NetworkObject playerPrefab;

        /// <summary>
        /// if connect host or client
        /// 
        /// for PlayerPrefab in hierarchy need NetworkTransform for correctly spawn host and clients
        /// </summary>
        public override void OnNetworkSpawn()
        {
            if (NetworkManager.Singleton != null && IsHost || IsClient) 
            {
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            }


            // check already connected users
            foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
                readyUsers[id] = false; // and set "Ready" toggle is false
        }

        public void OnClientConnected(ulong clientId)
        {

            int spawnIndex = 0;

            // if spawn server in scene, we skip it
            if (!IsServer) return;

            // spawn client in remaining points
            if (clientId != NetworkManager.Singleton.LocalClientId)
            {
                if(!readyUsers.ContainsKey(clientId))
                    readyUsers.Add(clientId, false);

                spawnIndex = NetworkManager.Singleton.ConnectedClientsIds.Count - 1;
            }

            if (SceneManager.GetActiveScene().name == "MenuScene")
                SpawnPlayer(spawnIndex, clientId);

        }

        public void OnClientDisconnected(ulong clientId)
        {
            if(readyUsers.ContainsKey(clientId))
                readyUsers.Remove(clientId);

        }

        /// <summary>
        /// set status "Ready" yes/no
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="currectStateIsReady"></param>
        /// <param name="newStateIsReady"></param>
        public void SetPlayerReady(ulong clientId, bool currectStateIsReady, bool newStateIsReady)
        {
            if (readyUsers.ContainsKey(clientId))
            {
                currectStateIsReady = newStateIsReady;

                readyUsers[clientId] = currectStateIsReady;
            }
        }

        void SpawnPlayer(int spawnIndex, ulong clientId) 
        {
            if (spawnIndex < pointsConnectionsUsers.Length)
            {
                Transform spawnPoint = pointsConnectionsUsers[spawnIndex];

                NetworkObject playerInstance = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);

                playerInstance.SpawnAsPlayerObject(clientId, destroyWithScene: false);
            }

            else
                Debug.LogError("Lobby is fulled!");
            
        }

        /// <summary>
        /// if disconnect host or client
        /// </summary>
        public override void OnNetworkDespawn()
        {
            if (NetworkManager.Singleton != null && IsHost || IsClient) 
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            }

        }
    }
}