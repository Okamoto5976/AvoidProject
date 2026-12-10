using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CharaData", menuName = "Scriptable Objects/Data/CharaDataSO")]
public class CharaDataSO : ScriptableObject
{
    public int m_charaID;
    public string m_name;

    [SerializeField] private List<CharaSpriteData> m_sprites;
    /// <summary>
    /// CharaDataListSOÇ©ÇÁãÅÇﬂÇÁÇÍÇΩCharaIDÇÃï\èÓÇìnÇ∑
    /// </summary>
    public Sprite GetExpressionSprite(int expressionId)
    {
        CharaSpriteData spriteData = m_sprites.Find(x => x != null && x.m_expressionID == expressionId);

        if(spriteData == null)
        {
            Debug.LogWarning($"Not Found CharaID : {expressionId}");
            return null;
        }

        return spriteData.m_sprite;
    }
}

[System.Serializable]
public class CharaSpriteData
{
    public int m_expressionID;
    //public string m_expressionName;
    public Sprite m_sprite;
}
