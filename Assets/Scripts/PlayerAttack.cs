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
    TestCharacter character;

    void start()
    {
        character = GetComponent<TestCharacter>();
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
            if(moveInput.x == 1)
            {
                //SetAttack(character.basicAttack[1]);
                Instantiate(hitboxPrefab, transform);
            }
            Instantiate(hitboxPrefab, transform);
        }
    }
}
