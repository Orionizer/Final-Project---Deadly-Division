using UnityEngine;

public class HealthController : MonoBehaviour
{
    BallController ballController;
    PlayerMovement playerMovement;
    Rigidbody2D playerRigidbody;
    int playerID = 1;
    [SerializeField] float health = 100f;
    [SerializeField] Vector2 HitSpeed = new Vector2(10f, 20f);


    private void Start()
    {
        ballController = FindAnyObjectByType<BallController>();
        playerRigidbody = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            if(ballController.hasBall == 0)
            {
                return;
            }
            if (ballController.hasBall == playerID)
            {
                return;
            }
            print("Oww");
            TakeDamage(ballController.GetSpeed());
        }
    }
    void TakeDamage(float damage)
    {
        health -= damage;
        print(health.ToString());
        playerRigidbody.linearVelocity = HitSpeed;
        playerMovement.isStunned = true;
        //StartCoroutine(playerMovement.Stun(2));
    }
}
