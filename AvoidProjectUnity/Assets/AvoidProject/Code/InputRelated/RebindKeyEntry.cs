using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


//パスをキーボードかコントローラーか
//キーボードならTextをTMPに表示
//コントローラーならSpriteをImageに表示

[System.Serializable]
public class RebindKeyEntry
{
    public KeySettingUI m_button;
    public Button m_keyButton => m_button.KeyButton;
    //public Image m_controllerButtonImage;

    //どのInputActionを変更するか
    public string m_actionName;

    //public Sprite m_controllerButtonSprite;
    public int m_bindingIndex;

    [System.NonSerialized]
    public InputAction m_action;

    [System.NonSerialized]
    public InputDeviceType m_deviceType;

    public void UpdateKeyText(string text) => m_button.UpdateKeyText(text);
    public void UpdateButtonImage(Sprite sprite) => m_button.UpdateButtonImage(sprite);
}
