using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public int playerID;
    private InputValue OnMove(InputValue input)
    {
        return input;
    }
    private InputValue OnAttack(InputValue input)
    {
        return input;
    }
}
