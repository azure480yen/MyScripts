using System.Collections.Generic;
using Csv;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class ShopItemData
{
    public int id;
    public int stok;
    public string name;

    public ShopItemData(int id, int stok, string name)
    {
        this.id = id;
        this.stok = stok;
        this.name = name;
    }
}
public static class Items 
{
    public static Item[] itemList = new Item[]
    {

    };
}

public class ItemData : MonoBehaviour
{
    [SerializeField] TextAsset csvAsset;

    //BackPackのスクリプト
    [SerializeField] BackPack backPackScript;

    //アイテムの名前を表示するテキストリスト
    [SerializeField] private List<TextMeshProUGUI> itemText = new List<TextMeshProUGUI>();

    //アイテムのリスト
    public List<ShopItemData> itemData = new List<ShopItemData>();
    private void Awake()
    {
        var csv = csvAsset.text;
        Items.itemList = CsvSerializer.Deserialize<Item>(csv);
    }
    void Start()
    {
        itemData.Clear();
        foreach (var row in Items.itemList)
        {
            itemData.Add(new ShopItemData(row.Id, 10, row.Name));
        }

        UpdateUI();
    }

    public void UpdateUI()
    {
        for (int i = 0; i < itemText.Count && i < itemData.Count; i++)
        {
            if (Items.itemList[i].Id != 3)
            {
                itemText[i].text = $"{itemData[i].name} × {itemData[i].stok}";
            }
        }
    }

    public void BuyItem(int id)
    {
            if (id >= 0 && id < itemData.Count)
            {

                if (itemData[id].stok > 0)
                {
                    backPackScript.Add(itemData[id].id, 1);
                    itemData[id].stok--;
                    UpdateUI();
                }

            }
    }
}