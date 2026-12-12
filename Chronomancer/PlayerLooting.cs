using UnityEngine;

public class PlayerLooting : MonoBehaviour
{
    private PlayerInput input;

    void Start()
    {
        input = GetComponent<PlayerInput>();
    }

    public void StartLooting()
    {
        input.StartLooting();
    }

    public void StopLooting()
    {
        input.StopLooting();
    }
}
