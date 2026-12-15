using System.Collections.Generic;
using UnityEngine;

public class BaseInitialize : MonoBehaviour
{
    //Dataの初期化（セーブロードは除外）
    //Enemyの選択　３つから選択
    //前回のRunTimeDataを引継ぎ（Shopの一部は除外）

    //StaticにあるDataを貰って反映する
    //最初の場合は　チュートリアルからロビー
    //普通の場合　メインからロビー　変わらない　DataをStaticに渡す　それを貰うから変わらいない
    //saveをロードした場合

    //2点の違うところは　敵のIDとかShopとかのリセット
    [SerializeField] private BaseDisplay m_baseDisplay;
    [SerializeField] private SaveManager m_saveManager;

    [SerializeField] private BaseManager m_baseManager;

    [SerializeField] private EnemyIdDataList m_enemyIdDataList;

    private void Awake()
    {
        GameDataManager.Initialize();
        Initialize();
        ManagerInitialize();

    }

    public void Initialize()
    {
        //日数を初期化
        GameDataManager.ResetActionCount();
        //Shopリセット
        GameDataManager.ResetItem();
        //Enemyリセット - Goldからレベルの高い敵を出す
        //Enemyを現在のGoldから厳選
        GameDataManager.ResetEnemyIDs();

        List<int> ids = new List<int>();
        foreach(var data in m_enemyIdDataList.m_enemyIdDataList)
        {
            ids.Add(data.m_id);
        }

        for(int i = 0; i < 3;  i++)
        {
            int num = Random.Range(0, ids.Count);
            GameDataManager.AddEnemyId(ids[num]);
            ids.RemoveAt(num);
        }

    }

    public void SaveDataLoader()
    {
        
    }

    public void ManagerInitialize()
    {
        m_baseDisplay.Initialize();
        m_saveManager.Initialize();

        m_baseManager.SetManager(m_saveManager);
        m_baseManager.Initialize();
    }
}
