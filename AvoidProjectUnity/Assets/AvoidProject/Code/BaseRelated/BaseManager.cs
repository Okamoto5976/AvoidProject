using UnityEngine;
using UnityEngine.UI;

public class BaseManager : MonoBehaviour
{
    //“ú”ŠÇ—
    //DataŠÇ—

    //BaseView‚âConversation‚Æ‚Â‚È‚®
    private SaveManager m_saveManager;

    [SerializeField] private Button m_conversationButton;
    [SerializeField] private Button m_shopButton;
    [SerializeField] private Button m_enhanceButton;
    [SerializeField] private Button m_inforButton;
    [SerializeField] private Button m_blessButton;
    [SerializeField] private Button m_saveButton;
    [SerializeField] private Button m_menuButton;
    //ƒV[ƒ“‚ÌØ‚è‘Ö‚¦

    public void SetManager(
        SaveManager save)
    {
        m_saveManager = save;
    }

    public void Initialize()
    {
        m_saveButton.onClick.AddListener(m_saveManager.OpenSave);
    }

}
