using System.Collections.Generic;
using UnityEngine;

public static class TextDataLoader
{
    private static Dictionary<int, LanguageText> m_textCache = new();

    public static string GetText(int textID)
    {
        // すでに取得済みならそのまま返す
        if (m_textCache.TryGetValue(textID, out LanguageText data))
        {
            return data.m_jpText;
        }

        Debug.LogError($"TextIDが見つかりません: {textID}");
        return string.Empty;
    }

    //1000, 2000 file name
    public static void LoadTextFile(int fileID)
    {
        string path = $"TextData/{fileID}";

        TextAsset json = Resources.Load<TextAsset>(path);

        if (json == null)
        {
            Debug.LogError($"文章データがありません: {path}");
            return;
        }

        TextDataList data =
            JsonUtility.FromJson<TextDataList>(json.text);

        if (data == null || data.m_texts == null)
        {
            Debug.LogError($"文章データの形式が不正です: {path}");
            return;
        }

        foreach (TextData textData in data.m_texts)
        {
            LanguageText languageData = new LanguageText();
            languageData.m_jpText = textData.m_jpText;
            languageData.m_enText = textData.m_enText;

            m_textCache[textData.m_textID] = languageData;
        }
    }
}

[System.Serializable]
public class LanguageText
{
    public string m_jpText;
    public string m_enText;
}
