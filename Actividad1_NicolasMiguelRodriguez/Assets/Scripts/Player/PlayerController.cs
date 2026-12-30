using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class PlayerController : MonoBehaviour
{
    //Movimiento horizontal
    private float horizontal;
    private float MovementSpeed;
    private float walkSpeed = 2f;
    private float runSpeed = 3f;

    //Salto
    private float jumpForce = 6f;

    //Deslizamiento por la Pared
    private float wallSliding = 0.5f;

    //Salto en Pared
    private bool isWallJumping;
    private float wallJumpDirection;
    private float wallJumpTime = 0.2f;
    private float wallJumpCounter;
    private float wallJumpDuration = 0.4f;
    private Vector2 wallJumpPower = new Vector2(2f, 4f);


    private bool IsWallSliding;
   
    //Giro de Sprite de Personaje
    private bool isfacingright = true;

    //Posición CheckPoint
    private Vector2 CheckPointPos;

    //Escalera
    private float vertical;
    private float ladderSpeed = 1f;
    private bool isLadder;
    private bool isClimbing;

    //Slider del Sistema de Estamina
    [SerializeField] private Slider staminaBar;
    private float currentStamina;
    private float maxStamina = 100f;

    private float sprintCost = 10f;

    protected CuerpoaCuerpo melee;

    private Coroutine staminaRecharge;
    private float staminaChargeRate = 5f;

    //Ataque Cuerpo a Cuerpo
    private float meleeCost = 10f;

    //Componentes agregados y que se reconocen dentro del editor (Layers, componentes, etc)
    [SerializeField]private Rigidbody2D rb;

    [SerializeField]private Transform groundCheck;
    [SerializeField]private Transform wallCheck;

    [SerializeField]private LayerMask groundLayer;
    [SerializeField]private LayerMask wallLayer;

    void Start()
    {
        currentStamina = maxStamina;

        staminaBar.minValue = 0f;
        staminaBar.maxValue = maxStamina;
        staminaBar.value = currentStamina;

        melee = GameObject.FindGameObjectWithTag("Player").GetComponent<CuerpoaCuerpo>();

    }

    // Update is called once per frame
    void Update()
    {
        //Movimiento Horizontal del Player
        horizontal = Input.GetAxisRaw("Horizontal");
        if (Input.GetKey(KeyCode.LeftShift))
        {
            MovementSpeed = runSpeed;
            currentStamina -= sprintCost * Time.deltaTime;

            if (currentStamina < 0)
            {
                currentStamina = 0;
                MovementSpeed = walkSpeed;
            }
            staminaBar.value = currentStamina;

            if (staminaRecharge != null)
            {
                // ANOTACION:      Pulir Coroutine con Bools de Acción y de Recarga de Estamina !!
                StopCoroutine(staminaRecharge);
            }
            staminaRecharge = StartCoroutine(RechargeStamina());
        }
        else
        {
            MovementSpeed = walkSpeed;

        }

        //Movimiento Vertical del Player
        vertical = Input.GetAxisRaw("Vertical");

        if (isLadder && Mathf.Abs(vertical) > 0f)
        {
            isClimbing = true;
        }

        //Salto del Player
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        //Permite al Player mantenerse más tiempo en el aire si mantiene pulsado la tecla de salto
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }

        wallSlide();
        wallJump();


        if (!isWallJumping)
        {
            flip();
        }


        //Atacar
        if (Input.GetKeyDown("q"))
        {
            if (currentStamina < meleeCost)
            {
                Debug.Log("No Stamina");
            }
            else
            {
                
                currentStamina -= meleeCost;
                staminaBar.value = currentStamina;
                melee.HitMelee();
               

                if (staminaRecharge != null)
                   StopCoroutine(staminaRecharge);
                staminaRecharge = StartCoroutine(RechargeStamina());
            }
        }
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * MovementSpeed, rb.linearVelocity.y);

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, vertical * ladderSpeed);
           
        }
        else
        {
            rb.gravityScale = 1f;
          
        }



        if (!isWallJumping && !isClimbing)
        {
            rb.linearVelocity = new Vector2(horizontal * MovementSpeed, rb.linearVelocity.y);
        }

    }

   
    public void UpdateCheckPoint(Vector2 pos) 
    {
        CheckPointPos = pos;
    
    }

    //Respawn
    IEnumerator Respawn(float duration)
    {
        rb.linearVelocity = new Vector2(0f, 0f);
        rb.simulated = false;
        transform.localScale = new Vector3(0f, 0f, 0f);

        yield return new WaitForSeconds(duration);

        transform.position = new Vector3(CheckPointPos.x, CheckPointPos.y,-2f);
        transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
        rb.simulated = true;
       
    }
    public void RespawnPlayer()
    {
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        transform.position = CheckPointPos;

    }

    //Recarga de Estamina
    private IEnumerator RechargeStamina() 
    {
        yield return new WaitForSeconds(1f);

        while (currentStamina < maxStamina )
        {
            currentStamina += staminaChargeRate /10f;

            if (currentStamina > maxStamina)
            {
                currentStamina = maxStamina;
            }
            staminaBar.value = currentStamina;
            yield return new WaitForSeconds(.1f);
        }
    }

    //Detección de Suelo
    private bool IsGrounded() 
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

    }

    //Detección de Pared
    private bool isWallSliding()
    {
        return Physics2D.OverlapCircle(wallCheck.position, 0.09f, wallLayer);

    }

    //Deslizamiento en Pared
    private void wallSlide() 
    {
     

        if (isWallSliding() && !IsGrounded() && horizontal != 0f && !isWallJumping)
        {
            IsWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, - wallSliding, float.MaxValue));
           
        }
        else
        {
            IsWallSliding = false;
            
        }
    }

    //Salto en Pared
    private void wallJump() 
    {
        if (IsWallSliding)
        {
            isWallJumping = false;
            wallJumpDirection = -transform.localScale.x;
            wallJumpCounter = wallJumpTime;

            CancelInvoke(nameof(StopWallJump));
        }
        else
        {
            wallJumpCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump") && wallJumpCounter > 0f)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
            wallJumpCounter = 0f;

            if (transform.localScale.x != wallJumpDirection)
            {
                isfacingright = !isfacingright;
                Vector3 localScale = transform.localScale;
                localScale.x *= -1f;
                transform.localScale = localScale;
            }

            Invoke(nameof(StopWallJump), wallJumpDuration);
        }
    
    }

    private void StopWallJump() 
    {

        isWallJumping = false;
    
    }



    //Entrada de Colisiones
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = true;
            
        }
    }

    //Salida de Colisiones
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isLadder = false;
            isClimbing = false;

        }
    }

    //Gira el Sprite del Player dependiendo de la dirección de su movimiento
    private void flip() 
    {
        if (horizontal > 0f && !isfacingright || horizontal < 0f && isfacingright)
        {
            isfacingright = !isfacingright;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    
    }
}
