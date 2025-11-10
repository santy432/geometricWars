using UnityEngine;

public class BossAI : MonoBehaviour
{
    public Transform playerTransform;
    public float detectionRange = 30f;
    public LayerMask detectionMask;

    // --- VARIABLES NUEVAS PARA EL ATAQUE ---
    [Header("Ataque")]
    public GameObject bulletPrefab;     // <-- NUEVO: Arrastra tu Prefab "EnemyBullet" aquí
    public Transform firePoint;         // <-- NUEVO: Un objeto vacío que marca de dónde dispara
    public float fireRate = 1f;         // <-- NUEVO: Disparos por segundo
    private float nextFireTime = 0f;    // <-- NUEVO: Un timer para controlar la cadencia

    private bool canSeePlayer = false;

    void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= detectionRange)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, distanceToPlayer, detectionMask);

            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                canSeePlayer = true;
                Debug.Log("¡Te veo, jugador!");

                // --- LÓGICA DE ATAQUE ---
                // Comprueba si "puede" ver al jugador Y si ya pasó el tiempo para el siguiente disparo
                if (Time.time >= nextFireTime)
                {
                    // ¡Dispara!
                    Shoot(directionToPlayer);

                    // Reinicia el timer
                    nextFireTime = Time.time + 1f / fireRate;
                }
            }
            else
            {
                canSeePlayer = false;
            }
        }
        else
        {
            canSeePlayer = false;
        }
    }

    // --- FUNCIÓN DE DISPARO NUEVA ---
    void Shoot(Vector2 direction)
    {
        // 1. Crear una instancia (copia) de la bala desde el Prefab
        // La bala se crea en la posición y rotación del "firePoint"
        GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. Obtener el script de la bala que acabamos de crear
        BulletBossMovement bulletScript = bulletGO.GetComponent<BulletBossMovement>();

        // 3. Decirle a la bala hacia dónde moverse (le pasamos la dirección)
        if (bulletScript != null)
        {
            bulletScript.SetDirection(direction);
        }
        else
        {
            Debug.LogError("El Prefab de la bala no tiene el script EnemyBullet.cs");
        }
    }


    void OnDrawGizmos()
    {
        if (playerTransform != null)
        {
            Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;
            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

            if (canSeePlayer)
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.red;
            }

            Gizmos.DrawRay(transform.position, directionToPlayer * distanceToPlayer);
        }
    }
}