using UnityEngine;

public class WallMove : MonoBehaviour
{
    [SerializeField] float UpperBound = 5;
    [SerializeField] float LowerBound = -5;
    [SerializeField] float MoveSpeed = 1;
    public bool directionPositive = true;
    float moveSpeed;

    void Update()
    {
        if (directionPositive == true)
        {
            moveSpeed = MoveSpeed;
        }
        else
        {
            moveSpeed = -1 * MoveSpeed;
        }
        transform.position += new Vector3(0f,moveSpeed * Time.deltaTime,0f);
        if (transform.position.y > UpperBound && directionPositive == true)
        {
            directionPositive = false;
        }
        if (transform.position.y < LowerBound && directionPositive == false)
        {
            directionPositive = true;
        }
    }
}
