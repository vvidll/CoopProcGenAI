using Unity.Netcode;
using UnityEngine;

namespace _Project.Scripts.NetworkingScripts
{
    [RequireComponent(typeof(NetworkObject))]
    public class NetworkUserCustomizer : NetworkBehaviour
    {
        [SerializeField] Color[] colorArray;

        [SerializeField] SkinnedMeshRenderer[] bodyCurrentColor;
        Color nextColor;

        NetworkVariable<Color> networkMaterialColor = new NetworkVariable<Color>
            (Color.white,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);

        private void Awake()
        {
            colorArray = new[]
            {
                Color.white,
                Color.blue,
                Color.green,
                Color.red,
                Color.yellow,
                Color.black,
                Color.violet
            };

        }

        // when connect client, host spawned without changed color!
        /*public override void OnNetworkSpawn()
        {
            networkMaterialColor.OnValueChanged += ChangeColorMaterialBodyHandler;
        }*/

        public void ChangeColorClickBtn(int currentColorIndex)
        {
            //Only the owner can invoke a ServerRpc that requires ownership!

            ChangeColorServerRpc(currentColorIndex);

            networkMaterialColor.OnValueChanged += ChangeColorMaterialBodyHandler;
        }

        /// <summary>
        /// send to info everyone about change color
        /// </summary>
        /// <param name="currentColorIndex"></param>
        [Rpc(SendTo.Everyone)]
        void ChangeColorServerRpc(int currentColorIndex) 
        {
            foreach (SkinnedMeshRenderer skinnedMeshRenderer in bodyCurrentColor) 
            {
                // .material.color - create a new copy material, for new connect user,
                // without ".material" color material changed for everyone
                skinnedMeshRenderer.material.color = colorArray[currentColorIndex];

                nextColor = skinnedMeshRenderer.material.color;

                Debug.Log("color is changed!");
            }


        }

        public void ChangeColorMaterialBodyHandler(Color previousColor, Color nextColor)
        {
            nextColor = this.nextColor;

            networkMaterialColor.Value = nextColor;
        }

        public override void OnNetworkDespawn()
        {
            networkMaterialColor.OnValueChanged -= ChangeColorMaterialBodyHandler;
        }
    }
}