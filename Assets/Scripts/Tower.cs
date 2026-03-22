using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Tower : MonoBehaviour
{
    public string towerName = "Torre Defensiva"; // Nombre de la torre
    public int maxHealth = 100; // Vida máxima
    private int currentHealth; // Vida actual

    [Header("Barra de Vida UI")]
    public Slider healthBarSlider; // Referencia a la barra de vida en el HUD

    void Start()
    {
        // Inicializar salud
        currentHealth = maxHealth;

        // Configurar barra de vida
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;
        }

        Debug.Log($"{towerName} creada con {currentHealth} de salud.");
    }

    // Método para recibir daño
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthBar();

        Debug.Log($"{towerName} recibió {damage} de daño. Salud actual: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Método para curar la torre
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        UpdateHealthBar();

        Debug.Log($"{towerName} fue curada por {amount}. Salud actual: {currentHealth}/{maxHealth}");
    }

    // Actualizar la barra de vida
    private void UpdateHealthBar()
    {
        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }
    }

    // Método cuando la torre muere
    private void Die()
    {
        Debug.Log($"{towerName} ha sido destruida.");
        Destroy(gameObject);
        // cambiar scena
        SceneManager.LoadScene("Lose");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión Desde ala torre con: " + collision.gameObject.name);
    }
}
