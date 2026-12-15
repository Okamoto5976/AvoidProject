using TMPro;
using UnityEngine;

public class BaseDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text m_actionCountText;
    [SerializeField] private TMP_Text m_goldText;

    private string ActionCountMax;

    private void OnEnable()
    {
        GameDataManager.UpdateGold += UpdateGoldText;
        GameDataManager.UpdateActionCount += UpdateActionCountText;
    }

    private void OnDisable()
    {
        GameDataManager.UpdateGold -= UpdateGoldText;
        GameDataManager.UpdateActionCount -= UpdateActionCountText;

    }

    public void Initialize()
    {
        ActionCountMax = GameDataManager.GetActionCountMax().ToString();
        string ActionCount = GameDataManager.GetActionCount().ToString();
        string Gold = GameDataManager.GetGold().ToString();
        m_actionCountText.text = $"Day {ActionCount}/{ActionCountMax}";
        m_goldText.text = $"Gold {Gold}";
    }

    private void UpdateGoldText()
    {
        string Gold = GameDataManager.GetGold().ToString();
        m_goldText.text = $"Gold {Gold}";
    }

    private void UpdateActionCountText()
    {
        string ActionCount = GameDataManager.GetActionCount().ToString();
        m_actionCountText.text = $"Day {ActionCount}/{ActionCountMax}";
    }
}
