using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Variables de los Enemigos (Clase base Padre)
    protected int eHP;
    protected float eMovementSpeed;

    protected PlayerController playerController;
    protected PlayerHP playerHP;

    protected CuerpoaCuerpo melee;

    public int damage;

    protected int eAttackDamage;


    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerHP = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHP>();

    }

    public void eTakeDamage(int pDamage) 
    {
        eHP -= pDamage;
        if (eHP <= 0)
        {
            eDeath();
        }
    
    }

    private void eDeath() 
    {

        Destroy(gameObject); 
    
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerHP.TakeDamage(damage);
        }


    }
}
