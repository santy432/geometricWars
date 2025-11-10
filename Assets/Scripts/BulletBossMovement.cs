using UnityEngine;

public class BulletBossMovement : MonoBehaviour
{
    public float speed = 10f; // Qué tan rápido se mueve la bala
    private Vector2 moveDirection;

    void Start()
    {
        // Se autodestruye después de 5 segundos para no llenar la escena
        Destroy(gameObject, 5f);
    }

    // Esta función la llamará el JEFE para decirle a la bala hacia dónde ir
    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    void Update()
    {
        // Mover la bala en la dirección asignada
        // Usamos Space.World para asegurarnos de que se mueva en coordenadas del mundo
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    // Como marcamos "Is Trigger" en el collider, usamos esta función
    void OnTriggerEnter2D(Collider2D other)
    {
        // Si la bala golpea algo con el tag "Player"
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡Golpeaste al jugador!");

            // --- AQUÍ VA LA LÓGICA DE DAÑO ---
            // Ejemplo: other.GetComponent<PlayerHealth>().TakeDamage(10);

            // Destruir la bala al impactar
            Destroy(gameObject);
        }
    }
}