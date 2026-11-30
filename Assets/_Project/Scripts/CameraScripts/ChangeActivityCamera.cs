using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.CamerScripts
{
    public class ChangeActivityCamera : NetworkBehaviour
    {
        [SerializeField] GameObject mainCamera;

        bool isActiveCamera = false;


        private void Update()
        {

            CheckOwnerForActivityContolCamera();

        }

        /// <summary>
        /// check who launch the game and show camera his, and hide camera to other client 
        /// </summary>
        void CheckOwnerForActivityContolCamera()
        {
            if (IsOwner && isActiveCamera == false)
            {
                if (SceneManager.GetActiveScene().name == "GameScene")
                {
                    mainCamera.SetActive(true);
                    Debug.Log("Camera active!");

                    isActiveCamera = true;
                }
            }
        }

    }
}