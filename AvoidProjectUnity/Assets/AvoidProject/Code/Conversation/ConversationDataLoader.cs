using UnityEngine;

public class ConversationDataLoader
{
    public ConversationData Load(int conversationID)
    {
        string category = "";

        switch(conversationID / 1000)
        {
            case 1:
                category = "Main";
                break;
            case 2:
                category = "Base";
                break;
            case 3:
                category = "Sub";
                break;
            default:
                Debug.LogError("No Category ConversationID");
                return null;
        }

        string path = $"Conversations/{category}/{conversationID}";

        TextAsset json = Resources.Load<TextAsset>(path);

        if(json == null)
        {
            Debug.LogError($"Not Found ConversationData : {path}");
            return null;
        }

        ConversationData data = JsonUtility.FromJson<ConversationData>(json.text);

        return data;
    }
}
