using UnityEngine;

public class StarWarText : MonoBehaviour
{
    public float scrollSpeed = 20f; // Velocidad de desplazamiento del texto
    public float perspectiveOffset = 5f; // Factor de perspectiva
    public float durationBeforeNext = 100f; // Tiempo antes de cambiar la escena (opcional)
    public string nextSceneName = "MainMenu"; // Nombre de la siguiente escena

    private Vector3 initialPosition;

    void Start()
    {
        // Guarda la posición inicial del texto
        initialPosition = transform.position;
    }

    void Update()
    {
        // Desplazar hacia arriba y aplicar perspectiva
        Vector3 currentPosition = transform.position;
        currentPosition += Vector3.up * scrollSpeed * Time.deltaTime;
        currentPosition.z -= perspectiveOffset * Time.deltaTime; // Simula un efecto de perspectiva
        transform.position = currentPosition;

        // Cambiar a la siguiente escena una vez pase un tiempo
        durationBeforeNext -= Time.deltaTime;
        Debug.Log("Time left: " + durationBeforeNext);
        if (durationBeforeNext <= 0)
        {
            LoadNextScene();
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }
}
