using _Project.Scripts.NetworkingScripts;
using Unity.Netcode;
using UnityEngine;

namespace _Project.Scripts.UIScripts
{
    public class ChangeColorButtonContoller : MonoBehaviour
    {
        /// <summary>
        /// get player prefab (clone) from scene and set color
        /// </summary>
        /// <param name="indexColor"></param>
        public void OnClick(int indexColor)
        {
            NetworkObject localPlayer = NetworkManager.Singleton.LocalClient.PlayerObject;

            if (localPlayer != null)
            {
                NetworkUserCustomizer customizer = localPlayer.GetComponent<NetworkUserCustomizer>();

                if (customizer != null)
                {
                    customizer.ChangeColorClickBtn(indexColor);
                }
            }
        }
    }
}