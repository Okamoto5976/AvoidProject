using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConversationManager : MonoBehaviour
{
    //UIが設定されてるかを管理すれば　シーン上のミスが減るのでは？

    //渡されたDataを表示するシステム

    [SerializeField] private TMP_Text m_dialogText;
    [SerializeField] private TMP_Text m_nameText;

    [SerializeField] private Image m_leftCharacterImage;
    [SerializeField] private Image m_rightCharacterImage;

    [SerializeField] private float m_charDelay = 0.04f;

    [SerializeField] private CharaDataListSO m_charaDataList;

    private ConversationDataLoader m_loader;

    private ConversationData m_currentData;
    private int m_currentIndex;
    private CharacterViewData m_currentLeftViewData;
    private CharacterViewData m_currentRightViewData;

    private Coroutine m_typeCoroutine;
    public bool IsTyping { get; private set; }

    [SerializeField] private Button m_testNextButton;

    private void Awake()
    {
        m_loader = new ConversationDataLoader();
        Clear();
        m_testNextButton.onClick.AddListener(NextDialog);

        m_rightCharacterImage.rectTransform.localScale =
            new Vector3(-1, 1, 1);
        //Test
        TextDataLoader.LoadTextFile(1000);
    }

    [ContextMenu("Start Conversation")]
    public void TestStartConversation()
    {
        int conversationId = 1001;

        StartConversation(conversationId);
    }

    public void StartConversation(int conversationId)
    {
        ConversationData data = m_loader.Load(conversationId);

        if (data == null) return;

        m_currentData = data;
        m_currentIndex = 0;

        Clear();
        DisplayCurrentDialog();
    }

    private void DisplayCurrentDialog()
    {
        DialogData dialog = m_currentData.m_dialogs[m_currentIndex];

        StopTyping();

        string message = TextDataLoader.GetText(dialog.m_textID);

        string name = m_charaDataList.GetCharaName(dialog.m_charaID);

        DisplayDialog(name, message);

        m_typeCoroutine = StartCoroutine(TypeText());
        //立ち絵の更新
        //左右に表示するキャラの情報を持ってる
        //SetActiveにするのか誰を映すのか
        UpdateCharacter(dialog.m_leftChara, true);
        UpdateCharacter(dialog.m_rightChara, false);
    }

    private void DisplayDialog(string name, string message)
    {
        m_nameText.text = name;
        m_dialogText.text = message;
        m_dialogText.ForceMeshUpdate();
        m_dialogText.maxVisibleCharacters = 0;
    }

    private IEnumerator TypeText()
    {
        IsTyping = true;
        int totalCharacters = m_dialogText.textInfo.characterCount;

        for(int i = 0; i < totalCharacters; i++)
        {
            m_dialogText.maxVisibleCharacters = i + 1;

            yield return new WaitForSecondsRealtime(m_charDelay);
        }

        m_dialogText.maxVisibleCharacters = totalCharacters;

        IsTyping = false;
        m_typeCoroutine = null;
    }

    private void CompleteText()
    {
        if (!IsTyping) return;

        StopTyping();

        m_dialogText.maxVisibleCharacters = m_dialogText.textInfo.characterCount;
    }

    private void UpdateCharacter(CharacterViewData data, bool isLeft)
    {
        if(data == null)
        {
            Debug.LogWarning($"Not Found CharaViewData : {data.m_charaID}");
            return;
        }

        Image target = null;

        if(isLeft)
        {
            target = m_leftCharacterImage;
        }
        else
        {
            target = m_rightCharacterImage;
        }


        //過去のDataからもし同じなら更新しないようにしたい

        switch (data.m_viewType)
        {
            case CharaViewType.None:
                break;
            case CharaViewType.Hide:
                target.gameObject.SetActive(false);
                break;
            case CharaViewType.Show:
                Sprite sprite = m_charaDataList.GetCharaSprite(data.m_charaID, data.m_expressionID);
                target.sprite = sprite;
                target.gameObject.SetActive(true);
                break;
        }


        //if (isLeft)
        //{
        //    m_currentLeftViewData = data;
        //}
        //else
        //{
        //    m_currentRightViewData = data;
        //}
    }

    public void NextDialog()
    {
        if (m_currentData == null) return;

        if(IsTyping)
        {
            CompleteText();
            return;
        }

        m_currentIndex++;

        if(m_currentIndex >= m_currentData.m_dialogs.Count)
        {
            EndConversation();
            return;
        }

        DisplayCurrentDialog();
    }

    private void EndConversation()
    {
        m_currentData = null;
        m_currentIndex = 0;
        Clear();
    }

    private void StopTyping()
    {
        if(m_typeCoroutine != null)
        {
            StopCoroutine(m_typeCoroutine);
            m_typeCoroutine = null;
        }
        IsTyping = false;
    }

    public void Clear()
    {
        m_nameText.text = "";
        m_dialogText.text = "";

        m_dialogText.maxVisibleCharacters = 0;

        m_leftCharacterImage.gameObject.SetActive(false);
        m_rightCharacterImage.gameObject.SetActive(false);
    }

}
