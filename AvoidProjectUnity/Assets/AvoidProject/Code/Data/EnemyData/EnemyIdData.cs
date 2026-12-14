using UnityEngine;

[CreateAssetMenu(fileName = "EnemyId", menuName = "Scriptable Objects/Data/EnemyIdData")]
public class EnemyIdData : ScriptableObject
{
    public int m_id;
    public string m_name;
    public int m_level;

    public int m_nameTextId;
    public int m_informationId;
    public int m_gold;

    public Sprite m_informationIcon;
    public Sprite m_charaIcon;

    //ゲーム内ステータス
}
