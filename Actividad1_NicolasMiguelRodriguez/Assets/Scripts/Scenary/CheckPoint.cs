using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    protected PlayerController playerController;
    

    private void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag ("Player"))
        {
            playerController.UpdateCheckPoint(transform.position);
        }
    }
}
