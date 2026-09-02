using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace AdvancedRogueLikeandPuzzleSystem
{
    public class Spawner : MonoBehaviour
    {
        [Header("Spawner Configs")]
        public float spawnInterval = 0.3f;
        public GameObject[] prefabTypes;
        public int TargetSpawnCount = 50;
        public int maxAlivePrefabs = 50;
        public bool canSpawn = false; // Disabled by default - enable after NavMesh is baked
        public Transform[] spawnPoints;
        
        [Header("Effect Settings")]
        public float effectShowTime = 2f;

        private int currentSpawned = 0;
        private List<GameObject> alivePrefabs = new List<GameObject>();
        private float spawnTimer = 0f;
        private float cleanupTimer = 0f;
        private float cleanupInterval = 1f;
        private int lastSpawnPointIndex = -1;
        private bool isSpawning = false;

        void Update()
        {
            cleanupTimer += Time.deltaTime;
            if (cleanupTimer >= cleanupInterval)
            {
                alivePrefabs.RemoveAll(item => item == null);
                cleanupTimer = 0f;
            }

            if (!canSpawn) return;
            if (currentSpawned >= TargetSpawnCount) return;
            if (alivePrefabs.Count >= maxAlivePrefabs) return;
            if (isSpawning) return;

            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                StartCoroutine(SpawnWithEffect());
            }
        }

        IEnumerator SpawnWithEffect()
        {
            isSpawning = true;
            
            if (prefabTypes.Length == 0 || spawnPoints.Length == 0)
            {
                isSpawning = false;
                yield break;
            }

            GameObject prefabToSpawn = prefabTypes[Random.Range(0, prefabTypes.Length)];
            int spawnIndex = GetRandomSpawnPointIndex();
            Transform spawnPoint = spawnPoints[spawnIndex];

            // Show effect (magic circle)
            GameObject effect = spawnPoint.GetChild(0).gameObject;
            effect.SetActive(true);

            // Wait for effect duration
            yield return new WaitForSeconds(effectShowTime);

            // Spawn enemy
            GameObject spawned = Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
            alivePrefabs.Add(spawned);
            currentSpawned++;
            lastSpawnPointIndex = spawnIndex;

            // Hide effect
            effect.SetActive(false);
            
            isSpawning = false;
        }

        int GetRandomSpawnPointIndex()
        {
            if (spawnPoints.Length <= 1)
                return 0;

            int index;
            do
            {
                index = Random.Range(0, spawnPoints.Length);
            } while (index == lastSpawnPointIndex);

            return index;
        }
        
        void Start()
        {
            // Hide all spawn effects at start
            foreach (Transform spawnPoint in spawnPoints)
            {
                if (spawnPoint.childCount > 0)
                {
                    spawnPoint.GetChild(0).gameObject.SetActive(false);
                }
            }
        }
    }
}
