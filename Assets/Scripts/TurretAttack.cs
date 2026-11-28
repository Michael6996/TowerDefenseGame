using UnityEngine;

public class TurretAttack : MonoBehaviour
{
    public float range = 8f;
    public float fireRate = 1f;
    public int damage = 10;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f / fireRate)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        EnemyHealth[] enemies =
    FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        EnemyHealth closestEnemy = null;

        float shortestDistance = range;

        foreach (EnemyHealth enemy in enemies)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    enemy.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
        {
            closestEnemy.TakeDamage(damage);

            Debug.Log("Turret Fired!");
        }
    }
}