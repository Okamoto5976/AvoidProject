using UnityEngine;
using System.Collections.Generic;

public static class GameDataManager
{
    public static OptionLanguage m_language;

    private static GameData m_data;
    public static GameData Data => m_data;

    public static void Initialize()
    {
        m_data = new GameData();
    }

    public static int GetActionCount() => m_data.ActionCount;
    public static void ResetActionCount() => m_data.ResetActionCount();
    public static bool SubstractActionCount(int amount) => m_data.SubstractActionCount(amount);
    public static int GetGold() => m_data.Gold;
    public static void AddGold(int amount) => m_data.AddGold(amount);
    public static bool SubstractGold(int amount) => m_data.SubstractGold(amount);

    //potion

    //item
    public static bool IsPurchased(int id) => m_data.IsPurchased(id);
    public static void AddItem(int id) => m_data.AddItem(id);
    public static void ResetItem() => m_data.ResetItem();

    //enemyids
    public static List<int> EnemyIDs() => m_data.EnemyIds;
    public static void AddEnemyId(int id) => m_data.AddEnemyID(id);
    public static void ResetEnemyIDs() => m_data.ResetEnemyIDs();

   //RuntimeData以外の　敵のSOのDataにアクセスできるようSOを持たせることを考える
}
