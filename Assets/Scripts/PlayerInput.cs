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
    
    
}
