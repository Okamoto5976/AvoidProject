using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ConversationData
{
    public int m_conversationID;
    public List<DialogData> m_dialogs;
}

[System.Serializable]
public class DialogData
{
    public int m_textID;
    public int m_charaID;
    public int m_eventID;

    public CharacterViewData m_leftChara;
    public CharacterViewData m_rightChara;
}

[System.Serializable]
public class CharacterViewData
{
    public CharaViewType m_viewType;
    public int m_charaID;
    public int m_expressionID;
}

public enum CharaViewType
{ 
    None,
    Hide,
    Show
}