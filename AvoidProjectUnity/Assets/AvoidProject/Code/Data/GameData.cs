using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    private const int m_actionCountMax = 5;
    public int ActionCountMax => m_actionCountMax;
    public int ActionCount;

    public void ResetActionCount()
    {
        ActionCount = m_actionCountMax;
    }

    public bool SubstractActionCount(int amount)
    {
        if (ActionCount < amount) return false;
        ActionCount -= amount;
        return true;
    }

    public int Gold;
    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public bool SubstractGold(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        return true;
    }
    //purchase item which (bool)

    private const int m_potionLimit = 5;
    public int PotionLimit => m_potionLimit;

    public int PotionAmount;
    public void UpdatePotionAmount(int amount)
    {
        PotionAmount = amount;
    }

    public void AddPotion(int amount)
    {
        PotionAmount += amount;
    }

    public List<int> PurchasedItemIds = new List<int>();

    public bool IsPurchased(int id)
    {
        return PurchasedItemIds.Contains(id);
    }
    public void AddItem(int id)
    {
        PurchasedItemIds.Add(id);
    }

    public void ResetItem()
    {
        PurchasedItemIds.Clear();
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
    private List<int> m_enemyIds = new List<int>();
    public List<int> EnemyIds => m_enemyIds;
    public void AddEnemyID(int id)
    {
        m_enemyIds.Add(id);
    }
    public void ResetEnemyIDs()
    {
        m_enemyIds.Clear();
    }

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
