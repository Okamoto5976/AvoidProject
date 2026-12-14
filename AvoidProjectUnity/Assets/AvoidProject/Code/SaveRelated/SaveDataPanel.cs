using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveDataPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text m_text;
    [SerializeField] private Button m_saveButton;
    [SerializeField] private Button m_deleteButton;

    public Button SaveButton => m_saveButton;
    public Button DeleteButton => m_deleteButton;
    
    public void UpdateText(string dayText, string goldText)
    {
        m_text.text = $"{dayText}  {goldText}";
    }

    public void ClearText(string text)
    {
        m_text.text = text ;
    }
}
