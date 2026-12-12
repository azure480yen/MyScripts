using System;
using System.IO;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
    private CharacterController controller;

    [Serializable]
    public class SaveData
    {
        public Vector3 Position;
    }

    [SerializeField] public Transform player;

    void Start()
    {
        controller = player.GetComponent<CharacterController>();
    }

    public void Save()
    {
        var SavePath = Application.persistentDataPath + "/PositionSave.json";
        SaveData save = new();
        save.Position = player.position;

        string saveJson = JsonUtility.ToJson(save);
        File.WriteAllText(SavePath, saveJson);

        Debug.Log("Saved: " + save.Position);
    }

    public void Load()
    {
        var SavePath = Application.persistentDataPath + "/PositionSave.json";

        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("Save file not found");
            return;
        }

        string loadJson = File.ReadAllText(SavePath);
        SaveData load = JsonUtility.FromJson<SaveData>(loadJson);

        Debug.Log("Load Position: " + load.Position);

        // ★ CharacterController を一時的に無効化して位置を直接セット
        controller.enabled = false;
        player.position = load.Position;
        controller.enabled = true;

        Debug.Log("Loaded position applied");
    }
}
