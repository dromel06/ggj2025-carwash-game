using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [Header("Configuraciones")]
    public Camera mainCamera; // Cámara principal, asigna manualmente si no es la predeterminada.

    void Update()
    {
        RotateTowardsMouse();
    }

    void RotateTowardsMouse()
    {
        if (mainCamera == null)
        {
            Debug.LogWarning("No se ha asignado una cámara. Intentando obtener la cámara principal...");
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("No hay una cámara principal asignada o disponible.");
                return;
            }
        }

        // Obtener la posición del mouse en coordenadas de mundo
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z; // Ignorar la profundidad si es un juego 2D.

        // Calcular la dirección desde el jugador hacia el mouse
        Vector3 direction = mousePosition - transform.position;

        // Calcular el ángulo en grados
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotar el jugador hacia el ángulo calculado
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
