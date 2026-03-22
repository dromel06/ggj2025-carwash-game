using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float lifeTime = 5f;
    public int damage = 10;
    public int healAmount = 5;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        var target = collision.gameObject.GetComponent<EnemyBase>();

        if (collision.gameObject.layer == LayerMask.NameToLayer("Tower"))
        {
            var tower = collision.gameObject.GetComponent<Tower>();
            tower.Heal(healAmount);
            Destroy(gameObject);
        }
        if (target != null)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }

    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("Trigger con: " + collider.gameObject.name);
        if (collider.gameObject.layer == LayerMask.NameToLayer("Tower"))
        {

            var tower = collider.gameObject.GetComponent<Tower>();
            tower.Heal(healAmount);
        }
    }


}
