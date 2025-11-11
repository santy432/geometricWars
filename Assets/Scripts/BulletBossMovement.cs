using UnityEngine;

public class BulletBossMovement : MonoBehaviour
{
    public float speed = 10f;
    private Vector2 moveDirection;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    //bullet direction function
    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    void Update()
    {
    // Direction of bullet using space world (coordenates)
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡Golpeaste al jugador!");

            Destroy(gameObject);
        }
    }
}