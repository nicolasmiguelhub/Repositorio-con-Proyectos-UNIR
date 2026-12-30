using UnityEngine;

public class FallTrigger : MonoBehaviour
{

    public int damage;
    protected PlayerController playerController;
    protected PlayerHP playerHP;
    

  



    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerHP = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHP>();
        
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            playerHP.TakeDamage(damage);
            playerController.RespawnPlayer();
           
        }
    }

}
