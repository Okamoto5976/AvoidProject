using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Enhance
{
    public int id;
    public string name;
    //public string information;
    public int money;
    public int count;
    public int value;

    public int nowCount;
    public int nowLevel;
}

[CreateAssetMenu(fileName = "EnhanceData", menuName = "Scriptable Objects/EnhanceData")]
public class EnhanceData : ScriptableObject
{
    [SerializeField] private List<Enhance> EnhanceDataList;

    public Enhance GetEnhance(int id)
    {
        for (int i = 0; i < EnhanceDataList.Count; i++)
        {
            if (id == EnhanceDataList[i].id)
            {
                return EnhanceDataList[i];
            }
        }
        return null;
    }

    public void Enhance(int id)
    {
        Enhance enhance = GetEnhance(id);
        enhance.nowCount++;
        if (enhance.nowCount >= enhance.count)
        {
            enhance.nowCount = 0;
            enhance.nowLevel++;
            LevelUp(id);
        }
        Debug.Log("強化完了");
    }

    private void LevelUp(int id)
    {
        Debug.Log("レベルアップ");
        //idで判別してレベルアップの恩恵を反映する
        //switch (id)//こういう想定
        //{
        //    case 0:
        //        break;
        //}
    }
}