using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

namespace _Project.Scripts.ProceduralGenerationScripts
{
    public class GenerateMapContoller : MonoBehaviour
    {
        [Header("NavMesh Surface")]
        [SerializeField] NavMeshSurface navMeshSurface;

        [Header("Prefabs Array")]
        [SerializeField] GameObject[] modulsPrefabsArray;

        [Header("Center Point For Generate Map")]
        [SerializeField] Transform pointStartGeneration;

        [Header("Spid Generate Map")]
        [SerializeField] float speedGenerate = .1f;

        [Header("Width and Height Map")]
        [SerializeField] float width = 30f;
        [SerializeField] float height = 30f;

        [Header("Padding From Borders")]
        [SerializeField] float padding = 2f;

        [Header("Max Count Spawned Prefabs")]
        [SerializeField] int maxCount = 20;
        [SerializeField] int currentCount = 0;

        [Header("Height For Spawn Prefabs")]
        [SerializeField] float yPosition = 0f;

        [Header("Min Distance")]
        [SerializeField] float minDistanceBetween = 1.5f;

        [Header("Count Free Point")]
        [SerializeField] int countFreePoint = 30;

        [Header("Yes/No Rotation for Spawned Prefabs")]
        [SerializeField] bool needRotation = true;
        private void Awake()
        {
            StartCoroutine(GenerateCoroutine());
        }

        IEnumerator GenerateCoroutine()
        {
            if (modulsPrefabsArray == null || modulsPrefabsArray.Length == 0)
                Debug.LogError("Prefabs Array equals null");

            // calculate padding from borders (minX = 0 (center point) - 30 * 0.5 ( -30 * 0.5 = -15 width) + 2 (padding)) = -13
            // and also for "maxX" but already equals 13 and X:[-13, 13] 26m ( 30 - 2 padding on each side borders)
            float minX = pointStartGeneration.position.x - width * .5f + padding;
            float maxX = pointStartGeneration.position.x + width * .5f - padding;

            float minZ = pointStartGeneration.position.z - height * .5f + padding;
            float maxZ = pointStartGeneration.position.z + height * .5f - padding;

            List<Vector3> spawnedPositions = new List<Vector3>();

            for (; currentCount < maxCount; currentCount++)
            {
                Vector3 position = Vector3.zero;
                bool found = false;

                // find free points
                for (int freePoint = 0; freePoint < countFreePoint; freePoint++)
                {
                    // take random point in map
                    position = new Vector3(
                        Random.Range(minX, maxX),
                        pointStartGeneration.position.y + yPosition,
                        Random.Range(minZ, maxZ));

                    bool tooClose = false;
                    foreach (var p in spawnedPositions)
                    {
                        // if too close -> enough 
                        if (Vector3.Distance(p, position) < minDistanceBetween) { tooClose = true; break; }
                    }

                    // if not too close we founded free place for spawn prefab
                    if (!tooClose) { found = true; break; }

                }

                // if not founded free place, continue found
                if (!found) continue;

                GameObject spawnRandomnPrefab = modulsPrefabsArray[Random.Range(0, modulsPrefabsArray.Length)];

                Quaternion rotation = needRotation ? Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) : Quaternion.identity;

                Instantiate(spawnRandomnPrefab, position, rotation);

                spawnedPositions.Add(position);

                yield return new WaitForSeconds(speedGenerate);


            }

            CreateNavMeshBake();
        }

        /// <summary>
        /// navMeshSurface.BuildNavMesh() bakes in play mode, example if we need bake after generation map
        /// </summary>
        void CreateNavMeshBake()
        {
            if (currentCount == maxCount)
                navMeshSurface.BuildNavMesh();
        }

    }
}