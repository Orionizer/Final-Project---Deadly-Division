using UnityEngine;

public class HealthController : MonoBehaviour
{
    BallController ballController;
    PlayerMovement playerMovement;
    LevelManager levelManager;
    Rigidbody2D playerRigidbody;
    Transform playerTransform;
    int playerID = 1;
    [SerializeField] float health = 100f;
    [SerializeField] Vector2 HitSpeed = new Vector2(10f, 20f);


    private void Start()
    {
        ballController = FindAnyObjectByType<BallController>();
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerTransform = GetComponent<Transform>();
        levelManager = FindAnyObjectByType<LevelManager>();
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
            if (health <= 0)
            {
                playerTransform.position = new Vector3(1000, 0, 0);
            }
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
    public float GetHealth()
    {
        return health;
    }
}
