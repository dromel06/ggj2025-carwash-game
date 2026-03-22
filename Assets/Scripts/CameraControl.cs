using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float smoothSpeed = 0.125f;      // Velocidad del movimiento suave
    public float edgeBuffer = 100f;        // Distancia al borde donde comienza el movimiento
    public float cameraMoveSpeed = 10f;    // Velocidad de desplazamiento de la cámara
    public float minX = -10f, maxX = 10f;  // Límites del desplazamiento horizontal de la cámara
    public float resetTime = 2f;           // Tiempo en segundos para regresar a posición inicial
    public float deadZone = 300f;          // Rango central donde el mouse no activa el movimiento

    private Camera cam;
    private Vector3 initialPosition;       // Posición inicial de la cámara
    private float timeSinceLastInput;      // Temporizador para el regreso a posición inicial

    void Start()
    {
        cam = Camera.main;
        initialPosition = transform.position; // Guardar posición inicial
    }

    void Update()
    {
        Vector3 mousePosition = Input.mousePosition;
        float screenWidth = Screen.width;

        bool isNearLeftEdge = mousePosition.x < edgeBuffer && mousePosition.x < screenWidth / 2 - deadZone / 2;
        bool isNearRightEdge = mousePosition.x > screenWidth - edgeBuffer && mousePosition.x > screenWidth / 2 + deadZone / 2;

        Vector3 desiredPosition = transform.position;

        if (Input.GetMouseButton(1)) // Si se presiona el botón derecho
        {
            timeSinceLastInput = 0f; // Reiniciar temporizador

            if (isNearLeftEdge)
            {
                desiredPosition.x -= cameraMoveSpeed * Time.deltaTime;
            }
            else if (isNearRightEdge)
            {
                desiredPosition.x += cameraMoveSpeed * Time.deltaTime;
            }
        }
        else// Si se soltó el botón derecho
        {
            timeSinceLastInput += Time.deltaTime;

            // Si pasan 2 segundos, regresar a posición inicial
            if (timeSinceLastInput >= resetTime)
            {
                desiredPosition = initialPosition;
            }
        }

        // Limitar el movimiento en X dentro de los límites
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
        desiredPosition.y = initialPosition.y; // Mantener la posición en Y
        desiredPosition.z = initialPosition.z; // Mantener la posición en Z

        // Movimiento suave hacia la posición deseada
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    }
}
