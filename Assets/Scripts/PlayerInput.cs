using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public int playerID;
    [SerializeField] GameObject playerPrefab;
    bool charActive = false;
    private InputValue OnMove(InputValue input)
    {
        return input;
    }
    private InputValue OnAttack(InputValue input)
    {
        if (charActive == false)
        {
            Instantiate(playerPrefab, transform);
            charActive = true;
        }
        return input;
    }
}
