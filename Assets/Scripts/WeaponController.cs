using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponController : MonoBehaviour
{
    public GameObject foamProjectile; // Prefab del proyectil de espuma
    public GameObject waterProjectile; // Prefab del proyectil de agua
    public Transform firePoint; // Punto de disparo del proyectil
    public Slider foamBar; // Barra de espuma en la UI
    public Slider proportionSlider; // Slider para controlar la proporción de agua y espuma
    public int numberOfProjectiles = 3; // Número de proyectiles disparados juntos
    public float spreadAngle = 15f; // Ángulo de dispersión de los proyectiles
    public float foamConsumptionRate = 50f; // Cantidad de espuma consumida por disparo
    public float foamRechargeRate = 5f; // Velocidad inicial de recarga de la espuma por segundo
    public float boostedRechargeRate = 75f; // Velocidad de recarga después de 3 segundos
    public float fireRate = 0.5f; // Intervalo entre disparos
    public float projectileForce = 10f; // Fuerza inicial del disparo

    private float nextFireTime = 0f; // Control del tiempo de disparo
    private float timeSinceLastShot = 0f; // Tiempo transcurrido desde el último disparo

    void Start()
    {
        foamBar.maxValue = 500f;
        foamBar.value = foamBar.maxValue;

        proportionSlider.minValue = 0f;
        proportionSlider.maxValue = 1f;
        proportionSlider.value = 0.5f; // Valor inicial equilibrado
    }

    void Update()
    {
        if (!Input.GetMouseButton(0))
        {
            timeSinceLastShot += Time.deltaTime;

            float rechargeRate = timeSinceLastShot >= 3f ? boostedRechargeRate : foamRechargeRate;
            if (foamBar.value < foamBar.maxValue)
            {
                foamBar.value += rechargeRate * Time.deltaTime;
            }
        }

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Fire();
            timeSinceLastShot = 0f;
        }
    }

    void Fire()
    {
        float foamProportion = proportionSlider.value;
        float totalFoamConsumption = foamConsumptionRate * foamProportion * numberOfProjectiles;

        // Ajustar la proporción si no hay suficiente espuma
        if (foamBar.value < totalFoamConsumption)
        {
            foamProportion = foamBar.value / (foamConsumptionRate * numberOfProjectiles);
        }

        // Consumir espuma total necesaria
        float foamToConsume = Mathf.Min(foamBar.value, foamConsumptionRate * foamProportion * numberOfProjectiles);
        foamBar.value -= foamToConsume;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // Asegurar que el z sea 0 (2D)
        Vector2 baseDirection = ((Vector2)(mousePosition - firePoint.position)).normalized;

        for (int i = 0; i < numberOfProjectiles; i++)
        {
            // Calcular ángulo de dispersión relativo a la dirección base
            float angleOffset = -spreadAngle / 2 + spreadAngle / (numberOfProjectiles - 1) * i;
            Vector2 projectileDirection = Quaternion.Euler(0, 0, angleOffset) * baseDirection;

            // Determinar tipo de proyectil (agua o espuma)
            GameObject projectile;
            bool isFoamProjectile = Random.value < foamProportion;

            if (isFoamProjectile && foamToConsume > 0)
            {
                projectile = Instantiate(foamProjectile, firePoint.position, Quaternion.identity);
            }
            else
            {
                projectile = Instantiate(waterProjectile, firePoint.position, Quaternion.identity);
            }

            ConfigureProjectileAppearance(projectile, isFoamProjectile);

            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(projectileDirection * projectileForce, ForceMode2D.Impulse);
            }
        }
    }

    void ConfigureProjectileAppearance(GameObject projectile, bool isFoamProjectile)
    {
        SpriteRenderer renderer = projectile.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            if (isFoamProjectile)
            {
                renderer.color = Color.white; // Blanco para proyectiles de espuma
            }
            else
            {
                renderer.color = new Color(0.3f, 0.6f, 1f, 1f); // Azul para proyectiles de agua
            }
        }

        ParticleSystem particles = projectile.GetComponent<ParticleSystem>();
        if (particles != null)
        {
            var emission = particles.emission;
            emission.rateOverTime = isFoamProjectile ? 50f : 10f;
        }
    }
}
