
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] private float RotationSpeed;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private GameObject Panel;

    Rigidbody2D rb;
    Animator anim;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        bool ShotInput = Input.GetButtonDown("Fire1");    
        if (ShotInput)
        {

        Instantiate(bullet, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pause();
        }
    }

    private void FixedUpdate()
    {
       //Movement//
       //Move w Keys//
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        Vector2 direccion = new Vector2(horizontalInput, verticalInput);

        rb.MovePosition(rb.position + direccion* Speed);
        
        
        //Aim w Mouse//
        Vector3 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
        Vector2 mDirection = new Vector2(mousePosition.x - transform.position.x, mousePosition.y - transform.position.y);
        transform.up = mDirection;
        //animation//
        if (verticalInput != 0 || horizontalInput != 0 )
        {
            anim.SetBool("IsMoving", true);

        }
        else
        {
            anim.SetBool("IsMoving", false);
        }
    }
    public void pause()
    {
        

        Time.timeScale = 0f;
        Panel.SetActive(true);


    }
    
}

////rotaciones
//float rotation = -horizontalInput * 200 * Time.fixedDeltaTime;
//rb.MoveRotation(rb.rotation + rotation);// rotacion con fuerzas//
//Vector2 direccion2 = transform.up * verticalInput;

////movimiento
//rb.AddForce(direccion2 * Speed, ForceMode2D.Impulse); // impulso con fuerzas//

