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
    void OnAttack(InputValue value)
    {
        if (value.isPressed == true)
        {
            Instantiate(hitboxPrefab, transform);
        }
    }
}
