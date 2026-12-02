using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.PlayerScripts
{
    public class PlayerSpawnController : NetworkBehaviour
    {
        NetworkVariable<Vector3> spawnPosition = new NetworkVariable<Vector3>(
            value: Vector3.zero,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
            );

        [Header("AUTO SET reference in GameScene")]
        [SerializeField] GameObject spawnPointPlayer;

        bool isSpawnedPlayer = false;

        private void Update()
        {
            if (SceneManager.GetActiveScene().name == "MenuScene" && spawnPointPlayer == null) return;


            if (SceneManager.GetActiveScene().name == "GameScene" && spawnPointPlayer == null)
                spawnPointPlayer = GameObject.FindGameObjectWithTag("PointSpawnPlayer");

            // idk why first teleporting in new spawn point in GameScene,
            // and then second teleporting in spawn point from MenuScene for Host
            if (spawnPointPlayer != null && !isSpawnedPlayer)
            {
                spawnPosition.Value = spawnPointPlayer.transform.position;

                transform.position = spawnPosition.Value;

                isSpawnedPlayer = true;
            }

        }
    }
}