using UnityEngine;
using UnityEngine.UI;

public class GameStartManager : MonoBehaviour
{
    [SerializeField] private Button m_startGameButton;
    [SerializeField] private Button m_continueGameButton;
    [SerializeField] private Button m_optionButton;
    [SerializeField] private Button m_quitButton;

    private void Awake()
    {
        m_startGameButton.onClick.AddListener(StartGame);
        m_continueGameButton.onClick.AddListener(ContinueGame);
        m_optionButton.onClick.AddListener(Option);
        m_quitButton.onClick.AddListener(Quit);

        //DataÇÃÉçÅ[Éh
        //StaticÇÃê›íË
    }

    private void StartGame()
    {
        //LoadScene
    }

    private void ContinueGame()
    {
        //Select save data
    }

    private void Option()
    {

    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
