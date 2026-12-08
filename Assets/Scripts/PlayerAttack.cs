using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] GameObject hitboxPrefab;
    [SerializeField] public float HitboxLifetime;
    [SerializeField] public Vector2 HitboxScale;
    [SerializeField] public Vector2 HitboxOffset;
    [SerializeField] public int HitSpeed;
    [SerializeField] public float HitAngle;
    Vector2 moveInput;
    //CharTest character;
    int HitboxDirection;
    float HitDirection;
    bool isFacingRight;

    void start()
    {
        //character = GetComponent<TestCharacter>();
    }

    void SetAttack(float Life, Vector2 Scale, Vector2 Offset, float Angle)
    {
        HitboxLifetime = Life;
        HitboxScale = Scale;
        HitboxOffset = Offset;
        HitAngle = Angle;
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    void OnAttack(InputValue value)
    {
        if (value.isPressed == true)
        {
            if (moveInput.x > 0)
            {
                HitboxOffset.x = 1;
                if (moveInput.y > 0)
                {
                    HitAngle = 45;
                }
                else if (moveInput.y < 0)
                {
                    HitAngle = 135;
                }
                else
                {
                    HitAngle = 90;
                }
            }
            if (moveInput.x < 0)
            {
                HitboxOffset.x = -1;
                if (moveInput.y > 0)
                {
                    HitAngle = -45;
                }
                else if (moveInput.y < 0)
                {
                    HitAngle = -135;
                }
                else
                {
                    HitAngle = -90;
                }
            }
            Instantiate(hitboxPrefab, transform);
        }
    }
}
