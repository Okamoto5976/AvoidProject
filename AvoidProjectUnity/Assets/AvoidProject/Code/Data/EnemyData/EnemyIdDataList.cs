using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "EnemyIdDataList", menuName = "Scriptable Objects/Data/EnemyIdDataList")]
public class EnemyIdDataList : ScriptableObject
{
    public List<EnemyIdData> m_enemyIdDataList = new List<EnemyIdData>();
}
