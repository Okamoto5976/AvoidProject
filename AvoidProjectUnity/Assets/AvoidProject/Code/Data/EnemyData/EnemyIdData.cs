using UnityEngine;

[CreateAssetMenu(fileName = "EnemyIdData", menuName = "Scriptable Objects/Data/EnemyIdData")]
public class EnemyIdData : ScriptableObject
{
    public int m_id;
    public string m_name;

    public int m_nameTextId;
    public int m_infomationId;
    public int m_gold;

    public Sprite m_infomationIcon;
    public Sprite m_charaIcon;

    //ゲーム内ステータス
}
