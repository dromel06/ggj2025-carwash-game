using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public float maxHealth = 100f;           // Vida máxima del enemigo
    public float minSpeed = 2f;                // Velocidad de movimiento del enemigo
    public float maxSpeed = 4f;                // Velocidad de movimiento del enemigo
    public float speed = 2f;                // Velocidad de movimiento del enemigo
    public float invincibilityDuration = 1f; // Duración de la intangibilidad
    public Color damageColor = Color.red;    // Color al recibir daño
    public Color normalColor = Color.white;  // Color normal
    public int damage = 10;               // Daño que inflige el enemigo
    public float attackRate = 1f;            // Intervalo entre ataques


    private SpriteRenderer spriteRenderer;   // Referencia al sprite
    private Collider2D enemyCollider;        // Referencia al collider
    private float currentHealth;             // Vida actual del enemigo
    private bool isInvincible = false;       // Estado de intangibilidad
    private Vector2 movementDirection;       // Dirección del movimiento
    [SerializeField]
    private bool canMove = true;              // Indica si el enemigo puede moverse
    private bool canAttack = true;            // Indica si el enemigo puede atacar
    private float nextAttackTime = 0f;       // Tiempo del siguiente ataque

    public delegate void EnemyDestroyed();
    public event EnemyDestroyed OnEnemyDestroyed;

    private void OnDestroy()
    {
        OnEnemyDestroyed?.Invoke();
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();
        currentHealth = maxHealth; // Inicializar la vida
        normalColor = spriteRenderer.color;  // Guardar el color original del enemigo

        // Inicia con un movimiento hacia la izquierda por defecto
        movementDirection = Vector2.left;
        canAttack = false;
        canMove = true;
        speed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Mueve al enemigo en la dirección especificada
        if (canMove)
        {
            transform.Translate(movementDirection * speed * Time.deltaTime);
        }
        if (canAttack && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackRate;
        }

    }

    public void TakeDamage(float damage)
    {
        if (isInvincible) return; // Ignorar el daño si es intangible

        currentHealth -= damage; // Reducir la vida del enemigo

        // Si la vida llega a 0, destruye al enemigo
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(HandleDamageEffect());
    }

    private System.Collections.IEnumerator HandleDamageEffect()
    {
        // Activar intangibilidad
        isInvincible = true;
        spriteRenderer.color = damageColor; // Cambiar color a rojo

        yield return new WaitForSeconds(invincibilityDuration);

        // Restaurar estado normal
        spriteRenderer.color = normalColor;
        isInvincible = false;
    }

    private void Die()
    {
        Destroy(gameObject); // Destruir al enemigo
    }

    public void SetMovementDirection(Vector2 newDirection)
    {
        movementDirection = newDirection.normalized;
    }

    private void Attack()
    {
        if (Physics2D.Raycast(transform.position, movementDirection, 1f, LayerMask.GetMask("Tower")).collider == null)
        {
            canMove = true;
            canAttack = false;
            return;
        }
        Tower tower = Physics2D.Raycast(transform.position, movementDirection, 1f, LayerMask.GetMask("Tower")).collider.gameObject.GetComponent<Tower>();
        if (tower != null)
        {
            tower.TakeDamage(damage);
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colisión con: " + collision.gameObject.name);
        if (collision.gameObject.layer == LayerMask.NameToLayer("Tower"))
        {
            Debug.Log("Colisión con torre");
            canMove = false; // Detener el movimiento
            canAttack = true; // Detener los ataques
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("Trigger con: " + collider.gameObject.name);
        if (collider.gameObject.layer == LayerMask.NameToLayer("Tower"))
        {
            Debug.Log("Colisión con torre");
            canMove = false; // Detener el movimiento
            canAttack = true; // Detener los ataques
        }
    }
}
