using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputSystem_Actions actions;
    public float speed;
    public float jumpForce;
    private float move;
    Rigidbody2D rb;
    public GameManager manager;
    public GameObject bulletPrefab;
    public GameObject shootLocation;
    private void Awake()
    {
        actions = new InputSystem_Actions();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        actions.Player.Enable();
        actions.Player.Move.performed += Movement;
        actions.Player.Move.canceled += Movement;
        actions.Player.Jump.performed += Jumping;
        actions.Player.Attack.performed += Attacking;
    }

    private void OnDisable()
    {
        actions.Player.Move.performed -= Movement;
        actions.Player.Move.canceled -= Movement;
        actions.Player.Jump.performed -= Jumping;
        actions.Player.Disable();
    }

    private void Movement(InputAction.CallbackContext ctx)
    {
        move = ctx.ReadValue<Vector2>().x;
    }


    private void Jumping(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            rb.linearVelocityY = jumpForce;
        }
    }

    private void Attacking(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Debug.Log("Shot fired");
            Instantiate(bulletPrefab, shootLocation.transform);
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocityX = move * speed;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("the player has collided with something");
        if (collision.gameObject.CompareTag("Enemy")){
            Debug.Log("Player has collided with enemy");
            UpdateTheGameManager();
        }
    }
    public void UpdateTheGameManager()
    {
        manager.gameOver();
    }


}