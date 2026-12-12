using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    Vector2 moveValue;
    private Rigidbody rb;
    public float movespeed = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnMove(InputValue value)
    {
        moveValue = value.Get<Vector2>();
        //Debug.Log("move:" + moveValue);
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
        this.transform.Translate(moveValue.x * Time.deltaTime * movespeed, 0, moveValue.y * Time.deltaTime * movespeed);
    }
}
