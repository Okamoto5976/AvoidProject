using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;

public class SaveManager : MonoBehaviour
{
    //セーブの表示
    private const int m_savePathCount = 3;

    [SerializeField] private GameObject m_saveCanvas;
    [SerializeField] private Button m_returnButton;

    [SerializeField] private List<SaveDataPanel> m_paneles = new List<SaveDataPanel>();

    public void Initialize()
    {
        for(int i = 0;  i < m_paneles.Count; i++)
        {
            int slot = i + 1;

            m_paneles[i].SaveButton.onClick.AddListener(() => Save(slot));
            m_paneles[i].DeleteButton.onClick.AddListener(() => Delete(slot));
        }

        m_returnButton.onClick.AddListener(CloseSave);
    }

    public void OpenSave()
    {
        UpdatePaneles();

        m_saveCanvas.SetActive(true);
    }

    private void UpdatePaneles()
    {
        for (int i = 0; i < m_savePathCount; i++)
        {
            GameData data = Load(i + 1);
            Debug.Log($"slot load {i + 1}");

            Debug.Log($"data is {data == null}");
            if (data == null)
            {
                string clear = "NEW";
                m_paneles[i].ClearText(clear);
                continue;
            }

            //TextDataから下ろす

            string dayText = data.Gold.ToString();
            string goldText = data.Gold.ToString();

            m_paneles[i].UpdateText(dayText, goldText);
        }
    }

    public void CloseSave()
    {
        m_saveCanvas.SetActive(false);
    }

    private string GetSavePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"SaveData{slot}.json");
    }

    public void Save(int slot)
    {
        Debug.Log($"slot {slot}");

        GameData data = GameDataManager.Data;

        string json = JsonUtility.ToJson(data, true);
        string path = GetSavePath(slot);
        File.WriteAllText(path, json);

        UpdatePaneles();
    }

    public GameData Load(int slot)
    {
        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            Debug.LogWarning("セーブデータがありません");
            return null;
        }
        string json = File.ReadAllText(path);
        return JsonUtility.FromJson<GameData>(json);
    }

    public void Delete(int slot)
    {
        string path = GetSavePath(slot);

        if(File.Exists(path))
        {
            File.Delete(path);
        }
        UpdatePaneles();
    }
}
