using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnhanceElement : MonoBehaviour
{
    public int id;

    [SerializeField] private TextMeshProUGUI m_levelText;
    [SerializeField] private Image m_guage;
    [SerializeField] private Image m_background;

    /// <summary>
    /// 初期化関数
    /// IDを記録、UIを表示、選択状態をオフ
    /// </summary>
    /// <param name="enhance"></param>
    public void Initialize(Enhance enhance)
    {
        id = enhance.id;
        ElementUpdate(enhance);
        Select(false);
    }

    /// <summary>
    /// 選択状態を切り替える関数
    /// </summary>
    /// <param name="isOn">オンにするかオフにするか</param>
    public void Select(bool isOn)
    {
        if (isOn)
        {
            m_background.color = Color.white;
        }
        else
        {
            m_background.color = Color.gray8;
        }
    }

    /// <summary>
    /// UIの表示を更新する関数
    /// </summary>
    /// <param name="enhance">強化項目のプロパティ</param>
    public void ElementUpdate(Enhance enhance)
    {
        m_levelText.text = $"Lv.{enhance.nowLevel}";
        m_guage.fillAmount = enhance.GetCountRatio();
    }
}
