using UnityEngine;

public static class GameDataManager
{
    private static GameData m_data;

    public static void Initialize()
    {
        m_data = new GameData();
    }

    public static int GetGold() => m_data.Gold;
    public static void AddGold(int amount) => m_data.AddGold(amount);
    public static bool SubstractGold(int amount) => m_data.SubstractGold(amount);

   //RuntimeData以外の　敵のSOのDataにアクセスできるようSOを持たせることを考える
}
