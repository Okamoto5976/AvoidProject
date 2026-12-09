using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnhanceManager : MonoBehaviour
{
    [Header("強化表示の要素")]
    [SerializeField] private TextMeshProUGUI m_enhanceName;
    [SerializeField] private TextMeshProUGUI m_nowLevel;
    [SerializeField] private Slider m_countGuage;
    [SerializeField] private TextMeshProUGUI m_enhancecost;
    [SerializeField] private Button m_enhanceButton;

    [Header("強化データSO")]
    [SerializeField] private EnhanceData m_enhanceData;


    [SerializeField] private Dictionary<string, EnhanceData> m_Dictionary;
    private int m_money;
    private int m_action;

    private int m_enhanceId;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
        {
            m_enhanceId--;
            DisplaySetting(m_enhanceId);
        }

        // 右矢印キー または Dキー が押された瞬間
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
        {
            m_enhanceId++;
            DisplaySetting(m_enhanceId);
        }
    }

    private void Initialize()
    {
        m_enhanceId = 0;
        m_money = 1000;//ここは実際はデータを取得する
        m_action = 3;//ここも仮
        DisplaySetting(m_enhanceId);
    }

    private void DisplaySetting(int id)
    {
        Enhance enhance = m_enhanceData.GetEnhance(id);
        m_enhanceName.text = enhance.name;
        m_nowLevel.text = $"Lv.{enhance.nowLevel}";
        m_countGuage.value = (float)enhance.nowCount / enhance.count;
        m_enhancecost.text = $"1 turn & {enhance.money}";
        m_enhanceButton.onClick.RemoveAllListeners();
        m_enhanceButton.onClick.AddListener(() => DicideEnhance(id));
    }

    private void DicideEnhance(int id)
    {
        int spendMoney = m_enhanceData.GetEnhance(id).money;
        if (m_action < 1)
        {
            Debug.LogError("行動可能回数が足りません");
            return;
        }
        if (m_money < spendMoney)
        {
            Debug.LogError("お金が足りません");
            return;
        }
        m_money -= spendMoney;
        m_action--;
        m_enhanceData.Enhance(id);
        DisplaySetting(id);
    }
}