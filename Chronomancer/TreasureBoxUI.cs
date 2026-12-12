using Csv;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ItemOverride
{
    public int itemID;
    public int count = 1;
}

[System.Serializable]
public class TreasureBoxUiList
{
    public GameObject itemImage;
    public TextMeshProUGUI detailText;
}

public class TreasureBoxUI : MonoBehaviour
{
    [SerializeField] List<ItemOverride> itemOverrides = new List<ItemOverride>();
    [SerializeField] List<TreasureBoxUiList> treasureUI = new List<TreasureBoxUiList>();
    [SerializeField] GameObject BackUI;
    [SerializeField] TextAsset csvAsset;

    private string[] BoxItems;                     // 表示用（名前 × 個数）
    private Dictionary<int, int> boxItemDict;      // 追加用（ID → 個数）
    private BackPack backPackScript;

    private void Start()
    {
        backPackScript = BackPack.Instance;
        BuildTreasureItems();
        HideTreasureBox();
    }

    private void BuildTreasureItems()
    {
        var csv = csvAsset.text;
        var items = CsvSerializer.Deserialize<Item>(csv);

        boxItemDict = new Dictionary<int, int>();
        List<string> displayList = new List<string>();

        foreach (var overrideData in itemOverrides)
        {
            int id = overrideData.itemID;
            int count = overrideData.count;

            var row = items.FirstOrDefault(x => x.Id == id);
            if (row == null)
                continue;

            // ID → 個数
            if (!boxItemDict.ContainsKey(id))
                boxItemDict[id] = count;
            else
                boxItemDict[id] += count;
        }

        // 表示用（名前 × 個数）
        foreach (var kv in boxItemDict)
        {
            int id = kv.Key;
            int count = kv.Value;

            var row = items.FirstOrDefault(x => x.Id == id);
            if (row != null)
            {
                displayList.Add($"{row.Name} ×{count}");
            }
        }

        BoxItems = displayList.ToArray();
    }

    public void ShowTreasureBox()
    {
        int count = Mathf.Min(BoxItems.Length, treasureUI.Count);

        for (int i = 0; i < count; i++)
        {
            treasureUI[i].detailText.text = BoxItems[i];
            treasureUI[i].detailText.transform.parent.gameObject.SetActive(true);
        }

        BackUI.SetActive(true);
    }

    public void HideTreasureBox()
    {
        for (int i = 0; i < treasureUI.Count; i++)
        {
            treasureUI[i].itemImage.SetActive(false);
            treasureUI[i].detailText.text = "";
        }

        BackUI.SetActive(false);
    }

    // ★ UI に表示されたアイテムを BackPack に追加する
    public void AddToBackPack()
    {
        foreach (var kv in boxItemDict)
        {
            int id = kv.Key;
            int count = kv.Value;

            backPackScript.Add(id, count);
            Debug.Log($"BackPack に追加: ID={id} ×{count}");
        }
    }

    // ★ 宝箱を閉じる時に追加するならここで呼ぶ
    public void OnCloseButton()
    {
        AddToBackPack();
        HideTreasureBox();
        Debug.Log("宝箱 UI を閉じた（アイテム追加済み）");
    }
}
