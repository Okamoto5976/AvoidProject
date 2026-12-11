using System;
using System.Collections.Generic;
using UnityEditor;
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

    public float GetCountRatio()
    {
        return (float)nowCount / count;
    }
}

[System.Serializable]
public class EnhanceRuntimeData
{
    public int nowCount;
    public int nowLevel;
}

[CreateAssetMenu(fileName = "EnhanceData", menuName = "Scriptable Objects/EnhanceData")]
public class EnhanceData : ScriptableObject
{
    [SerializeField] private List<Enhance> EnhanceDataList;

    /// <summary>
    /// 初期化関数
    /// 強化項目のIDをリストのインデックスに合わせる(ついでに重複回避)
    /// </summary>
    public void Initialize()
    {
        for (int i = 0; i < EnhanceDataList.Count; i++)
        {
            EnhanceDataList[i].id = i;
        }
    }

    /// <summary>
    /// 強化項目のプロパティを取得する関数
    /// </summary>
    /// <param name="id">効果項目のID</param>
    /// <returns>強化項目のプロパティ</returns>
    public Enhance GetEnhance(int id)
    {
        return EnhanceDataList[id];
    }

    /// <summary>
    /// 強化項目の数を取得する関数
    /// </summary>
    /// <returns>強化項目の数<returns>
    public int GetEnhanceCount()
    {
        return EnhanceDataList.Count;
    }

    /// <summary>
    /// 強化をデータに反映する関数
    /// </summary>
    /// <param name="id">強化項目のID</param>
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

    /// <summary>
    /// レベルアップ処理をする関数
    /// </summary>
    /// <param name="id">強化項目のID</param>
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

#if UNITY_EDITOR
[CustomEditor(typeof(EnhanceData))]
[CanEditMultipleObjects]
public class EnhanceDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (GUILayout.Button("強化状態をリセット"))
        {
            EnhanceData enhanceData = (EnhanceData)target;

            for (int id = 0; id < enhanceData.GetEnhanceCount(); id++)
            {
                Enhance enhance = enhanceData.GetEnhance(id);
                enhance.nowCount = 0;
                enhance.nowLevel = 0;
            }
        }
    }
}
#endif