using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CharaDataListSO", menuName = "Scriptable Objects/Data/CharaDataListSO")]
public class CharaDataListSO : ScriptableObject
{
    [SerializeField] private List<CharaDataSO> m_charaDataList;
    /// <summary>
    /// Chara‚Ì–¼‘O‚ğ“n‚·ŠÖ”
    /// </summary>
    public string GetCharaName(int charaId)
    {
        CharaDataSO charaData = m_charaDataList.Find(x => x != null && x.m_charaID == charaId);

        if (charaData == null)
        {
            Debug.LogWarning($"Not Found CharaID : {charaId}");
            return null;
        }

        return charaData.m_name;
    }
    /// <summary>
    /// Chara‚ÌSprite‚ğ“n‚·ŠÖ”
    /// </summary>
    public Sprite GetCharaSprite(int charaId, int expressionId)
    {
        CharaDataSO charaData = m_charaDataList.Find(x => x != null && x.m_charaID == charaId);

        if (charaData == null)
        {
            Debug.LogWarning($"Not Found CharaID : {charaId}");
            return null;
        }

        return charaData.GetExpressionSprite(expressionId);
    }
}
