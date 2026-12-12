using System.Collections.Generic;
using System.Reflection;
using Csv;
using TMPro;
using UnityEngine;

public class ShowBackPackUI : MonoBehaviour
{
    [System.Serializable]
    public class Data
    {
        public int itemNum;
        public string name;

        public Data(int itemNum, string name)
        {
            this.itemNum = itemNum;
            this.name = name;
        }
    }

    [SerializeField] private TextAsset csvAsset;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject inventoryButtonPrefab;
    [SerializeField] private GameObject scrollView;
    [SerializeField] private int coinItemId = 1;

    private BackPack backPackScript;
    private Dictionary<int, string> idToName = new Dictionary<int, string>();
    private List<GameObject> pooledButtons = new List<GameObject>();

    private void Awake()
    {
        backPackScript = BackPack.Instance;
        LoadCsv();
    }

    private void Start()
    {
        HideUI();
        UpdateUI();
    }

    private void LoadCsv()
    {
        idToName.Clear();
        if (csvAsset == null) return;

        var csvText = csvAsset.text;
        try
        {
            var rows = CsvSerializer.Deserialize<Item>(csvText);
            foreach (var r in rows)
            {
                if (!idToName.ContainsKey(r.Id))
                    idToName[r.Id] = r.Name;
            }
            return;
        }
        catch { }

        try
        {
            var rows2 = CsvSerializer.Deserialize<Item>(csvText);
            foreach (var r in rows2)
            {
                if (!idToName.ContainsKey(r.Id))
                    idToName[r.Id] = r.Name;
            }
        }
        catch
        {
            Debug.LogWarning("ShowBackPackUI: CSV の読み込みに失敗しました。フォーマットを確認してください。");
        }
    }

    public void UpdateUI()
    {
        if (backPackScript == null) backPackScript = BackPack.Instance;
        if (backPackScript == null) return;

        var possessions = backPackScript.GetAllPossessions();
        EnsurePoolSize(possessions.Count);

        for (int i = 0; i < pooledButtons.Count; i++)
            pooledButtons[i].SetActive(false);

        for (int i = 0; i < possessions.Count; i++)
        {
            var p = possessions[i];
            var itemId = p.ItemId;
            var qty = p.Quantity;
            string name = idToName.TryGetValue(itemId, out var n) ? n : $"ID:{itemId}";

            var btn = pooledButtons[i];
            btn.SetActive(true);

            var text = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
                text.text = $"{name} × {qty}";

            var inventoryButton = btn.GetComponent<InventoryButton>();
            if (inventoryButton != null)
            {
                inventoryButton.SetItem(itemId, this, backPackScript);

                if (itemId == coinItemId)
                {
                    var mi = inventoryButton.GetType().GetMethod("SetUsable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (mi != null)
                    {
                        mi.Invoke(inventoryButton, new object[] { false });
                    }
                    else
                    {
                        mi = inventoryButton.GetType().GetMethod("SetConsumable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (mi != null)
                            mi.Invoke(inventoryButton, new object[] { false });
                    }
                }
            }
        }
    }

    private void EnsurePoolSize(int required)
    {
        if (pooledButtons.Count == 0 && content.childCount > 0)
        {
            for (int i = 0; i < content.childCount; i++)
            {
                var child = content.GetChild(i).gameObject;
                pooledButtons.Add(child);
            }
        }

        while (pooledButtons.Count < required)
        {
            var go = Instantiate(inventoryButtonPrefab, content);
            pooledButtons.Add(go);
        }
    }

    public void HideUI()
    {
        scrollView.SetActive(false);
        gameObject.SetActive(false);
    }

    public void ShowUI()
    {
        gameObject.SetActive(true);
        scrollView.SetActive(true);
        UpdateUI();
    }
}
