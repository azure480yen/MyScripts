using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class TreasureAnimate : MonoBehaviour
{
    public bool isOpen = false;
    public bool isClose = true;
    [SerializeField] TreasureBox treasureBox;

    public void Open()
    {
        Debug.Log("Open");
        isOpen = true;
        isClose = false;
    }
    public void Close()
    {
        Debug.Log("Close");
        isClose = true;
        isOpen = false;
    }
    public void Update()
    {
        if (isOpen)
        {
            this.transform.DORotate(new Vector3(transform.eulerAngles.x,transform.eulerAngles.y,-120), 0.2f).SetEase(Ease.OutBounce);
        }
        if (isClose)
        {
            this.transform.DORotate(new Vector3(transform.eulerAngles.x,transform.eulerAngles.y,0), 0.2f).SetEase(Ease.OutBounce);
        }
      
    }
}
