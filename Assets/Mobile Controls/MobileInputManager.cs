using UnityEngine;

public class MobileInputManager : MonoBehaviour
{
    public static MobileInputManager Instance;

    public MobileJoystick joystick;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("MobileInputManager created!");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (joystick == null)
        {
            Debug.LogError("JOYSTICK NOT ASSIGNED TO MobileInputManager!");
        }
        else
        {
            Debug.Log("Joystick successfully connected to MobileInputManager");
        }
    }

    public Vector2 GetMovementInput()
    {
        if (joystick != null)
        {
            Vector2 input = joystick.InputVector;

        
            if (input.magnitude > 0.01f)
            {
                Debug.Log("📱 MobileInputManager sending input: " + input);
            }

            return input;
        }
        else
        {
            Debug.LogError("❌ Joystick is NULL in GetMovementInput!");
            return Vector2.zero;
        }
    }
}