using UnityEngine;

public class BossAI : MonoBehaviour
{
    public Transform playerTransform;
    public float detectionRange = 30f;
    public LayerMask detectionMask;

    [Header("Attack")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1f;
    private float nextFireTime = 0f;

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
                Debug.Log("SIENDO ATACADO");

                if (Time.time >= nextFireTime)
                {
                    Shoot(directionToPlayer);

                    // Reset timer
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

    void Shoot(Vector2 direction)
    {
        // create bullet from firepoint
        GameObject bulletGO = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        BulletBossMovement bulletScript = bulletGO.GetComponent<BulletBossMovement>();

        // bullet direction move
        if (bulletScript != null)
        {
            bulletScript.SetDirection(direction);
        }
        else
        {
            Debug.LogError("el Prefab de la bala no tiene el script EnemyBullet.cs");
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