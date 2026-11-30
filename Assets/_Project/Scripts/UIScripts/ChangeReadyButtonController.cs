using _Project.Scripts.NetworkingScripts;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UIScripts
{
    public class ChangeReadyButtonController : MonoBehaviour
    {
        [SerializeField] Toggle toggle;

        public void OnValueChanged()
        {
            NetworkObject localClient = NetworkManager.Singleton.LocalClient.PlayerObject;

            if (localClient != null)
            {
                NetworkReadyUser usersReady = localClient.GetComponent<NetworkReadyUser>();

                if (usersReady == null)
                    Debug.LogError($"Missed References: UsersReady {usersReady}");

                if (usersReady != null)
                {
                    usersReady.IsOnChangedClickToggle(toggle.isOn);

                    Debug.Log($"isOn called! {toggle.isOn}");
                }
            }
        }
    }
}