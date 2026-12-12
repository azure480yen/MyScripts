using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MoveAxis { get; private set; }
    public bool Dash { get; private set; }
    public bool Crouch { get; private set; }
    public bool Jump { get; private set; }
    public bool IsLooting { get; private set; }
    public bool IsFalling { get; set; }

    public void StartLooting() => IsLooting = true;
    public void StopLooting() => IsLooting = false;

    void Update()
    {
        // Looting 中は入力を無効化
        if (IsLooting)
        {
            MoveAxis = Vector2.zero;
            Dash = false;
            Crouch = false;
            Jump = false;
            Save = false;
            Load = false;
            return;
        }

       
        float h = 0f;
        float v = 0f;

        if (Keyboard.current.aKey.isPressed) 
        {
            h -= 1f;
        }
        if (Keyboard.current.dKey.isPressed) 
        {
            h += 1f;
        }
        if (Keyboard.current.sKey.isPressed) 
        {
            v -= 1f;
        }
        if (Keyboard.current.wKey.isPressed) 
        {
            v += 1f;
        }

        MoveAxis = new Vector2(h, v).normalized;

        // Shift / Space
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            Dash = true;
        }
        else if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
        {
            Dash = false;
        }
        
        Jump = Keyboard.current.spaceKey.wasPressedThisFrame;
    }
}