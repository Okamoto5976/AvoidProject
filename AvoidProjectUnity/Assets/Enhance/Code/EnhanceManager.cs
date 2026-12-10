using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnhanceManager : MonoBehaviour
{
    [Header("強化表示の要素")]
    [SerializeField] private TextMeshProUGUI m_nameText;
    [SerializeField] private TextMeshProUGUI m_nowLevel;
    [SerializeField] private Slider m_countGuage;
    [SerializeField] private TextMeshProUGUI m_costText;
    [SerializeField] private Button m_dicideButton;

    [Header("その他の表示")]
    [SerializeField] private TextMeshProUGUI m_moneyText;
    [SerializeField] private TextMeshProUGUI m_actionText;

    [Header("強化データSO")]
    [SerializeField] private EnhanceData m_enhanceData;

    [Header("強化項目のリスト")]
    [SerializeField] private Transform m_elementsParent;
    [SerializeField] private GameObject m_elementPrefab;
    private List<EnhanceElement> m_enhanceElements;

    private int m_money;
    private int m_action;

    private int m_previousEnhanceId;
    private int m_enhanceId;
    private int m_enhanceIdMax;

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame)
        {
            m_previousEnhanceId = m_enhanceId;
            m_enhanceId--;
            if (m_enhanceId < 0)
            {
                m_enhanceId = m_enhanceIdMax - 1;
            }
            DisplaySetting(m_enhanceId);
            ElementSelect(m_previousEnhanceId, m_enhanceId);
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame)
        {
            m_previousEnhanceId = m_enhanceId;
            m_enhanceId++;
            if (m_enhanceId >= m_enhanceIdMax)
            {
                m_enhanceId = 0;
            }
            DisplaySetting(m_enhanceId);
            ElementSelect(m_previousEnhanceId, m_enhanceId);
        }
    }

    /// <summary>
    /// 初期化関数
    /// SOなどの他の初期化、変数の初期化、UI表示の生成、その他の初期化
    /// </summary>
    private void Initialize()
    {
        m_enhanceData.Initialize();
        m_previousEnhanceId = 0;
        m_enhanceId = 0;
        m_money = 1000;//ここは実際はデータを取得する
        m_action = 10;//ここも仮
        m_enhanceElements = new();
        m_enhanceIdMax = m_enhanceData.GetEnhanceCount();
        for (var id = 0; id < m_enhanceIdMax; id++)
        {
            GameObject obj = Instantiate(m_elementPrefab, m_elementsParent);
            EnhanceElement element = m_elementsParent.GetChild(id).GetComponent<EnhanceElement>();
            m_enhanceElements.Add(element);
            element.Initialize(m_enhanceData.GetEnhance(id));
        }
        DisplaySetting(m_enhanceId);
        ElementSelect(m_previousEnhanceId, m_enhanceId);
    }

    /// <summary>
    /// メイン表示パネルのUIを更新する関数
    /// </summary>
    /// <param name="id">強化項目のID</param>
    private void DisplaySetting(int id)
    {
        Enhance enhance = m_enhanceData.GetEnhance(id);
        m_nameText.text = enhance.name;
        m_nowLevel.text = $"Lv.{enhance.nowLevel}";
        m_countGuage.value = enhance.GetCountRatio();
        m_costText.text = $"Cost : 1 turn & {enhance.money}";
        m_dicideButton.onClick.RemoveAllListeners();
        m_dicideButton.onClick.AddListener(() => OnDicideEnhance());
        m_moneyText.text = $"Money : {m_money}";
        m_actionText.text = $"Action : {m_action}";
    }

    /// <summary>
    /// 強化項目のUIの選択状態を切り替える関数
    /// </summary>
    /// <param name="disabled">一つ前のID</param>
    /// <param name="enabled">現在のID</param>
    private void ElementSelect(int disabled, int enabled)
    {
        m_enhanceElements[disabled].Select(false);
        m_enhanceElements[enabled].Select(true);
    }

    /// <summary>
    /// 強化を確定する関数
    /// </summary>
    private void OnDicideEnhance()
    {
        int spendMoney = m_enhanceData.GetEnhance(m_enhanceId).money;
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
        m_enhanceData.Enhance(m_enhanceId);
        DisplaySetting(m_enhanceId);
        m_enhanceElements[m_enhanceId].ElementUpdate(m_enhanceData.GetEnhance(m_enhanceId));
    }

    /// <summary>
    /// 強化項目のEnhanceElementコンポーネントを取得する関数
    /// </summary>
    /// <param name="id">強化項目のID</param>
    /// <returns>強化項目のEnhanceElementコンポーネント</returns>
    //private EnhanceElement GetEnhanceElement(int id)
    //{
    //    for (int i = 0; i < m_enhanceElements.Count; i++)
    //    {
    //        if (id == m_enhanceElements[i].id)
    //        {
    //            return m_enhanceElements[i];
    //        }
    //    }
    //    return null;
    //}
}