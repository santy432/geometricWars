using UnityEngine;

public class bulletMovement : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] public float damage = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 4f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, Speed * Time.deltaTime, 0);
    }
}
