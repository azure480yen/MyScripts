using System.Collections.Generic;
using Csv;
using UnityEngine;

public class BackPack : MonoBehaviour
{
    public static BackPack Instance;

    public List<(int itemID, int itemNum)> backPack =
        new List<(int itemID, int itemNum)>();

    [SerializeField] TextAsset csvAsset;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
         foreach (var row in Items.itemList)
        {
            Add(row.Id, 0);
        }
    }

    public void Add(int itemID, int itemNum)
    {
        for (int i = 0; i < backPack.Count; i++)
        {
            if (backPack[i].itemID == itemID)
            {
                backPack[i] =
                    (itemID, backPack[i].itemNum + itemNum);

                Debug.Log(
                    "追加: ID=" + itemID +
                    " 個数=" + backPack[i].itemNum
                );

                return;
            }
        }
        backPack.Add((itemID, itemNum));
        Debug.Log(
            "追加: ID=" + itemID +
            " 個数=" + itemNum
        );
    }

    public void CheckBackPack()
    {
        Debug.Log("=== BackPack ===");

        foreach (var item in backPack)
        {
            Debug.Log(
                "ID=" + item.itemID +
                " 個数=" + item.itemNum
            );
        }
    }

    public bool UseItem(int itemID)
    {
        for (int i = 0; i < backPack.Count; i++)
        {
            if (backPack[i].itemID == itemID)
            {
                // 個数が0以下ORコインなら使用できない
                if (backPack[i].itemNum <= 0||itemID==3)
                {
                    return false;
                }
                int itemNum = backPack[i].itemNum - 1;

                if (itemNum <= 0)
                {
                    backPack.RemoveAt(i);
                }
                else
                {
                    backPack[i] = (itemID, itemNum);
                }

                return true;
            }
        }

        return false;
    }
}