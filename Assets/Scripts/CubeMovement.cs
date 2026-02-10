using UnityEngine;

public class RandomCubeMover : MonoBehaviour
{
    public float speed = 3f;
    public float changeTime = 2f;

    private Vector3 direction;
    private float timer;

    void Start()
    {
        PickNewDirection();
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            PickNewDirection();
        }
    }

    void PickNewDirection()
    {
        direction = new Vector3(
            Random.Range(-1f, 1f),
            0f,
            Random.Range(-1f, 1f)
        ).normalized;

        timer = changeTime;
    }
}
