using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class TextData
{
    public int m_textID;
    public string m_jpText;
    public string m_enText;
}

[System.Serializable]
public class TextDataList
{
    public List<TextData> m_texts;
}
