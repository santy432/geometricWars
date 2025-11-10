using UnityEngine;
using UnityEngine.SceneManagement;

public class health : MonoBehaviour
{
    [SerializeField] public float aHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (aHealth > 0)
        {
            if (collision.gameObject.CompareTag("EnemieBullet"))
            {
                aHealth -= collision.gameObject.GetComponent<bulletMovement>().damage; // Reduce health by bullet damage
                Destroy(collision.gameObject); // Destroy the bullet after it hits the enemy
                Debug.Log("Enemy hit! Remaining health: " + aHealth); // Log the remaining health for debugging
                if (aHealth <= 0)
                {
                    Destroy(gameObject); // Destroy the enemy if health is zero or less
                    //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                    SceneManager.LoadScene(3);
                }
            }
        }
    }



}
