using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;

    private Transform hq;

    void Start()
    {
        hq = GameObject.Find("HQ").transform;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            hq.position,
            speed * Time.deltaTime
        );
    }
}
