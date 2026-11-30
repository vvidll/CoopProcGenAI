using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.PlayerScripts
{
    public class PlayerSpawnController : MonoBehaviour
    {
        [Header("AUTO SET reference in GameScene")]
        [SerializeField] GameObject spawnPointPlayer;

        int countCheckPosition = 0;

        private void Update()
        {
            if (SceneManager.GetActiveScene().name == "MenuScene" && spawnPointPlayer == null) return;


            if (SceneManager.GetActiveScene().name == "GameScene" && spawnPointPlayer == null)
                spawnPointPlayer = GameObject.FindGameObjectWithTag("PointSpawnPlayer");

            DoubleCheckPosition();
        }

        /// <summary>
        /// while idk why when player transition in the game scene, 
        /// after first change position, his teleporting in another position
        /// if do two check position and set them, become all ok
        /// 
        /// maybe this happens from SceneTransition.cs, or NetworkObject component in SceneTransition prefab
        /// </summary>
        void DoubleCheckPosition()
        {
            if (this.transform.position != spawnPointPlayer.transform.position && spawnPointPlayer != null
        && countCheckPosition < 2)
            {
                switch (countCheckPosition)
                {
                    case 0:
                        this.transform.position = spawnPointPlayer.transform.position;
                        Debug.Log($"The player is spawned! {this.transform.position} and\n {spawnPointPlayer.transform.position}");

                        countCheckPosition = 1;
                        break;

                    case 1:
                        this.transform.position = spawnPointPlayer.transform.position;
                        Debug.Log($"The player is spawned! {this.transform.position} and\n {spawnPointPlayer.transform.position}");

                        countCheckPosition = 2;
                        break;


                }
            }
        }

    }
}