using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //Variables de los Enemigos (Clase base Padre)
    protected int eHP;
    protected float eMovementSpeed;

    protected PlayerController playerController;
    protected PlayerHP playerHP;

    public int damage;

    protected int eAttackDamage;
    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerHP = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHP>();


    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerHP.TakeDamage(damage);
        }
    }
}
