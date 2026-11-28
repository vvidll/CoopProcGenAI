using System.Text.RegularExpressions;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Project.Scripts.NetworkingScripts
{
    public class NetworkManagerUI : MonoBehaviour
    {
        [SerializeField] NetworkUsersConnections networkUsersConnections;

        [SerializeField] MainMenu mainMenu;

        //[SerializeField] string ipAddress = "127.0.0.1";
        [SerializeField] ushort port = 7777;

        [Header("Toggle Ready isOn")]
        [SerializeField] Toggle toggleReadyBtn;

        [Header("Text for Connect to Lobby ")]
        [SerializeField] TMP_Text ipAddressText;
        [SerializeField] TMP_Text portText;

        [Header("Create Lobby")]
        [SerializeField] Button createLobbyBtn;
        [Header("Connect to Lobby")]
        [SerializeField] Button connectBtn;
        [Header("Disconnect from Lobby")]
        [SerializeField] Button disconnectBtn;

        [Header("Button Start Game (ONLY HOST)")]
        [SerializeField] Button startGame;

        [SerializeField] string gameScene = "GameScene";

        private void Awake()
        {
            if (createLobbyBtn == null || connectBtn == null)
                Debug.LogError("References Buttons: Button (Host) or Button (Client) eguals null!");

            startGame.onClick.AddListener(() => 
            {
                SceneTransition.Instance.RegisterCallbacks();
                SceneTransition.Instance.SwitchScene(gameScene);
            });

            createLobbyBtn.onClick.AddListener(() =>
            {
                StartLobby();
            });

            connectBtn.onClick.AddListener(() => 
            {
                Connect();
            });

            disconnectBtn.onClick.AddListener(() => 
            {
                Disconnect();
            });
        }

        private void Update()
        {

            foreach (bool ready in networkUsersConnections.readyUsers.Values)
            {
                // if in dictionary not have one more false, all values true 
                if (networkUsersConnections.readyUsers.Count > 0 &&
                   !networkUsersConnections.readyUsers.ContainsValue(false)) 
                {
                    if (NetworkManager.Singleton.IsHost) 
                        startGame.gameObject.SetActive(true);
                    
                }

                if (ready == false)
                {
                    if (NetworkManager.Singleton.IsHost)
                        startGame.gameObject.SetActive(false);
                }
            }

        }

        public void StartLobby() 
        {
            var utpTransport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;

            // spawn and connect host
            if (utpTransport)
            {
                utpTransport.SetConnectionData(Sanitize(ipAddressText.text), port);

                Debug.Log("Local Client Id: " + NetworkManager.Singleton.LocalClientId);
            }

            // if StartHost() equals false
            if (!NetworkManager.Singleton.StartHost())
            {
                Debug.LogError("Failed to start host!");
            }
        }

        public void Connect() 
        {
            var utpTransport = (UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport;

            // spawn and connect client
            if (utpTransport)
            {
                utpTransport.SetConnectionData(Sanitize(ipAddressText.text), port);

                Debug.Log("Local Client Id: " + NetworkManager.Singleton.LocalClientId);
            }

            // if StartClient() equals false
            if (!NetworkManager.Singleton.StartClient())
            {
                Debug.LogError("Failed to start client");
            }
        }

        public void Disconnect()
        {
            NetworkManager.Singleton.Shutdown();

            foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
                networkUsersConnections.readyUsers.Remove(id);

            startGame.gameObject.SetActive(false);
            toggleReadyBtn.isOn = false;

            mainMenu.HideLobby();
        }

        /// <summary>
        /// For clear address field, if user write not correct address
        /// </summary>
        /// <param name="dirtyString"></param>
        /// <returns></returns>
        static string Sanitize(string dirtyString)
        {
            return Regex.Replace(dirtyString, "[^A-Za-z0-9.]", "");
        }



    }
}