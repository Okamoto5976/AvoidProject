using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    private int m_gold;
    public int Gold => m_gold;
    public void AddGold(int amount)
    {
        m_gold += amount;
    }

    public bool SubstractGold(int amount)
    {
        if (m_gold < amount) return false;
        m_gold -= amount;
        return true;
    }
    //purchase item which (bool)

    private const int m_potionLimit = 5;
    public int PotionLimit => m_potionLimit;

    private int m_potionAmount;
    public int PotionAmount => m_potionAmount;
    public void UpdatePotionAmount(int amount)
    {
        m_potionAmount = amount;
    }

    public void AddPotion(int amount)
    {
        m_potionAmount += amount;
    }

    private List<int> m_PurchasedItemIds = new List<int>();

    public bool IsPurchased(int id)
    {
        return m_PurchasedItemIds.Contains(id);
    }
    public void AddItem(int id)
    {
        m_PurchasedItemIds.Add(id);
    }

    //enhance player value (int)
    private List<EnhanceRuntimeData> m_enhanceData = new List<EnhanceRuntimeData>();
    public List<EnhanceRuntimeData> EnhanceData => m_enhanceData;
    public void SetEnhanceData(List<EnhanceRuntimeData> data)
    {
        m_enhanceData.Clear();
        m_enhanceData = data;
    }

    //ロード時にはEnhanceの基準データ（どこからlv1,2なのか）　を確認して強化を適応

    //会話回数
    public List<NPCConversationCount> m_npcConversationCount = new List<NPCConversationCount>();

    //EnemyInformation
    public List<int> m_enemyId;

    //purchase Information　which
    public List<int> m_purchaseEnemyInfoNum;

    //===<StageSelectScene>===
    public bool HasTimeLimit;
    //which enemy
    public int m_selectEnemyId;
    //===<DemeritSelectScene>===
    private List<int> m_DebuffList = new();     //後にランタイムデータに移動




}

[System.Serializable]
public class NPCConversationCount
{
    public int ID;
    public int Count;
}
