using UnityEngine;
using UnityEngine.InputSystem;

public class TreasureBox : MonoBehaviour
{
    [SerializeField] TreasureAnimate treasureAnimate;
    [SerializeField] TreasureBoxUI TreasureBoxUI;
    private PlayerInput playerInput;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {   
            playerInput = other.GetComponent<PlayerInput>();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {   
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                treasureAnimate.Open();
                
                if (playerInput != null)
                {
                    playerInput.StartLooting();
                }
                
                if (TreasureBoxUI != null)
                {
                    TreasureBoxUI.ShowTreasureBox();
                }
                
                PlayerInput.IsLooting = true;
            }
            
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                treasureAnimate.Close();
             
                TreasureBoxUI.OnCloseButton();
                if (playerInput != null)
                { 
                    playerInput.StopLooting();
                
                }
                PlayerInput.IsLooting = false; 

                if (TreasureBoxUI != null)
                {
                    TreasureBoxUI.HideTreasureBox();
                }   
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            if (playerInput != null)
            
                playerInput.StopLooting();

            playerInput = null;
        }
    }
}
