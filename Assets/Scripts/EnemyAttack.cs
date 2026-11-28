using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 10;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "HQ")
        {
            HQHealth hq =
                collision.gameObject.GetComponent<HQHealth>();

            hq.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}