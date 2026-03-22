using System.Collections.Generic;
using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [Header("Configuraciones")]
    public List<Sprite> cloudSprites; // Lista de sprites de nubes
    public GameObject cloudPrefab;   // Prefab de la nube con un SpriteRenderer

    [Header("Áreas de Generación")]
    public float spawnXOffset = 2f; // Distancia fuera de la pantalla donde aparecen las nubes (lado derecho)
    public Vector2 spawnYRange = new Vector2(-5f, 5f); // Rango vertical donde aparecen las nubes

    [Header("Intervalo de Spawn Aleatorio (en segundos)")]
    public float minSpawnInterval = 1f; // Intervalo mínimo entre spawns
    public float maxSpawnInterval = 3f; // Intervalo máximo entre spawns

    [Header("Opcional")]
    public float cloudSpeedMin = 1f; // Velocidad mínima de las nubes
    public float cloudSpeedMax = 3f; // Velocidad máxima de las nubes

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        ScheduleNextSpawn(); // Programar la primera nube
    }

    void SpawnCloud()
    {
        if (cloudSprites.Count == 0 || cloudPrefab == null)
        {
            Debug.LogWarning("¡No hay sprites de nubes o prefab asignados!");
            return;
        }

        // Calcular posición de aparición a la derecha de la cámara
        float spawnX = mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x + spawnXOffset;
        float spawnY = Random.Range(spawnYRange.x, spawnYRange.y);

        Vector2 spawnPosition = new Vector2(spawnX, spawnY);

        // Instanciar la nube
        GameObject newCloud = Instantiate(cloudPrefab, spawnPosition, Quaternion.identity);

        // Configurar el sprite de la nube aleatoriamente
        SpriteRenderer cloudRenderer = newCloud.GetComponent<SpriteRenderer>();
        if (cloudRenderer != null)
        {
            cloudRenderer.sprite = cloudSprites[Random.Range(0, cloudSprites.Count)];
        }

        // Agregar movimiento a la nube
        float randomSpeed = Random.Range(cloudSpeedMin, cloudSpeedMax);
        newCloud.AddComponent<CloudMover>().speed = randomSpeed;

        // Programar el próximo spawn con un intervalo aleatorio
        ScheduleNextSpawn();
    }

    void ScheduleNextSpawn()
    {
        float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
        Invoke(nameof(SpawnCloud), randomInterval);
    }
}

public class CloudMover : MonoBehaviour
{
    public float speed = 1f;

    void Update()
    {
        // Mover la nube a la izquierda
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Destruir la nube si sale del lado izquierdo de la pantalla
        if (transform.position.x < Camera.main.ScreenToWorldPoint(Vector3.zero).x - 2f)
        {
            Destroy(gameObject);
        }
    }
}
