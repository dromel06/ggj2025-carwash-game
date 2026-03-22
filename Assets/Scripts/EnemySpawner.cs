using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemySpawnInfo
    {
        public GameObject enemyPrefab;
        public int spawnCount; // Cantidad de enemigos a generar por grupo
    }

    public float minSpawnTime = 1f; // Tiempo entre generación de enemigos
    public float maxSpawnTime = 3f; // Tiempo entre generación de enemigos
    public float spawnTime = 1f; // Tiempo entre generación de enemigos

    public List<EnemySpawnInfo> enemiesToSpawn;
    public float minSpawnInterval = 5f; // Intervalo entre diferentes grupos
    public float maxSpawnInterval = 10f; // Intervalo entre diferentes grupos
    public float spawnInterval = 5f; // Intervalo entre diferentes grupos
    private Dictionary<GameObject, int> spawnQueue;
    private int activeEnemies = 0;

    void Start()
    {
        PrepareSpawnQueue();
        StartCoroutine(SpawnEnemies());
    }

    private void PrepareSpawnQueue()
    {
        spawnQueue = new Dictionary<GameObject, int>();
        foreach (var spawnInfo in enemiesToSpawn)
        {
            if (!spawnQueue.ContainsKey(spawnInfo.enemyPrefab))
            {
                spawnQueue[spawnInfo.enemyPrefab] = spawnInfo.spawnCount;
            }
        }
    }

    private System.Collections.IEnumerator SpawnEnemies()
    {
        foreach (var spawnInfo in enemiesToSpawn)
        {
            for (int i = 0; i < spawnInfo.spawnCount; i++)
            {
                // Generar un enemigo
                Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y);
                GameObject spawnedEnemy = Instantiate(spawnInfo.enemyPrefab, spawnPosition, Quaternion.identity);

                // Incrementar el contador de enemigos activos
                activeEnemies++;
                EnemyBase enemyScript = spawnedEnemy.GetComponent<EnemyBase>();
                if (enemyScript != null)
                {
                    enemyScript.OnEnemyDestroyed += HandleEnemyDestroyed;
                }

                // Esperar un segundo antes de generar el siguiente enemigo del mismo grupo
                spawnTime = Random.Range(minSpawnTime, maxSpawnTime);
                yield return new WaitForSeconds(spawnTime);
            }

            // Esperar el intervalo entre grupos de enemigos
            spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void HandleEnemyDestroyed()
    {
        activeEnemies--;

        // Si ya no quedan enemigos activos ni en cola, cambiar a la escena de victoria
        if (activeEnemies <= 0 && spawnQueue.Count == 0)
        {
            ChangeToVictoryScene();
        }
    }

    private void ChangeToVictoryScene()
    {
        SceneManager.LoadScene("Win"); // Cambia "Win" al nombre de tu escena de victoria
    }
}
