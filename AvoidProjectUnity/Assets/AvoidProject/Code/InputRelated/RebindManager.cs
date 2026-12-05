using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class RebindManager : MonoBehaviour
{
    //Key Controller共通部分はInterfaceで　関数を減らす
    //Index操作は　状態　つないだコントローラーや　画面によってIndexの制限を変更して
    //使いまわす

    [SerializeField] private List<RebindKeyEntry> m_rebindActionKeyBoardList;
    [SerializeField] private int m_keyBoardLeftLength;
    [SerializeField] private int m_keyBoardRightLength;
    private int m_rebindKeyBoardIndex;


    [SerializeField] private List<RebindKeyEntry> m_rebindActionControllerList;
    [SerializeField] private int m_controllerLeftLength;
    [SerializeField] private int m_controllerRightLength;
    private int m_rebindControllerIndex;

    [SerializeField] private GameObject m_somethingInputGuidePanel;

    private InputActionRebindingExtensions.RebindingOperation m_rebindingOperation;

    private InputProvider m_inputProvider;
    private InputSystem_Actions m_action;

    private void Awake()
    {
        foreach(var k in m_rebindActionKeyBoardList)
        {
            k.m_deviceType = InputDeviceType.Keyboard;
        }

        foreach(var c in m_rebindActionControllerList)
        {
            c.m_deviceType = InputDeviceType.Controller;
        }
    }

    public void Initialize(InputProvider provider)
    {
        m_inputProvider = provider;
        m_action = m_inputProvider.InputActions;

        foreach(var entry in m_rebindActionKeyBoardList)
        {
            entry.m_action = m_action.asset.FindAction(entry.m_actionName);
            UpdateDisplay(entry);

            RebindKeyEntry target = entry;

            entry.m_keyButton.onClick.AddListener(
                () => StartRebind(target)
                );
        }

        foreach(var entry in m_rebindActionControllerList)
        {
            entry.m_action = m_action.asset.FindAction(entry.m_actionName);
            UpdateDisplay(entry);

            RebindKeyEntry target = entry;

            entry.m_keyButton.onClick.AddListener(
                () => StartRebind(target)
                );
        }
    }

    public void OpenKeyConfig()
    {
        m_rebindKeyBoardIndex = -1;
        m_rebindControllerIndex = -1;
        foreach(var entry in m_rebindActionKeyBoardList)
        {
            entry.m_button.SetAnim(false);
        }

        foreach(var entry in m_rebindActionControllerList)
        {
            entry.m_button.SetAnim(false);
        }
    }

    public void UpdateKeyBoardConfigSelect(Vector2 input)
    {
        //if (InputDeviceState.CurrentDevice != InputDeviceType.Keyboard) return;

        if(input == Vector2.zero) return;

        //最初に入力すると始まる場所
        if(m_rebindKeyBoardIndex == -1)
        {
            m_rebindKeyBoardIndex = 0;
            //Anim
            m_rebindActionKeyBoardList[0].m_button.SetAnim(true);
            return;
        }

        int column = m_rebindKeyBoardIndex >= m_keyBoardLeftLength ? 1 : 0;
        int row = m_rebindKeyBoardIndex >= m_keyBoardLeftLength
            ? m_rebindKeyBoardIndex - m_keyBoardLeftLength
            : m_rebindKeyBoardIndex;

        int oldIndex = m_rebindKeyBoardIndex;

        if(input.x > 0)
        {
            column = 1;
        }
        else if (input.x < 0)
        {
            column = 0;
        }

        if(input.y > 0)
        {
            row--;
        }
        else if(input.y < 0)
        {
            row++;
        }

        int maxRow = column == 0 ? m_keyBoardLeftLength - 1 : m_keyBoardRightLength - 1;

        row = Mathf.Clamp(row, 0, maxRow);

        m_rebindKeyBoardIndex = column == 0
            ? row
            : row + m_keyBoardLeftLength;

        m_rebindActionKeyBoardList[oldIndex].m_button.SetAnim(false);

        m_rebindActionKeyBoardList[m_rebindKeyBoardIndex].m_button.SetAnim(true);
    }

    public void UpdateControllerConfigSelect(Vector2 input)
    {
        //if (InputDeviceState.CurrentDevice != InputDeviceType.Controller) return;

        if (input == Vector2.zero) return;

        //最初に入力すると始まる場所
        if (m_rebindControllerIndex == -1)
        {
            m_rebindControllerIndex = 0;
            //Anim
            m_rebindActionControllerList[0].m_button.SetAnim(true);
            return;
        }

        int column = m_rebindControllerIndex >= m_controllerLeftLength ? 1 : 0;
        int row = m_rebindControllerIndex >= m_controllerLeftLength
            ? m_rebindControllerIndex - m_controllerLeftLength
            : m_rebindControllerIndex;

        int oldIndex = m_rebindControllerIndex;

        if (input.x > 0)
        {
            column = 1;
        }
        else if (input.x < 0)
        {
            column = 0;
        }

        if (input.y > 0)
        {
            row--;
        }
        else if (input.y < 0)
        {
            row++;
        }

        int maxRow = column == 0 ? m_controllerLeftLength - 1 : m_controllerRightLength - 1;

        row = Mathf.Clamp(row, 0, maxRow);

        m_rebindControllerIndex = column == 0
            ? row
            : row + m_controllerLeftLength;

        m_rebindActionControllerList[oldIndex].m_button.SetAnim(false);

        m_rebindActionControllerList[m_rebindControllerIndex].m_button.SetAnim(true);
    }

    public void DecideKeyBoardRebind()
    {
        RebindKeyEntry entry = null;

        if (m_rebindKeyBoardIndex == -1) return;

        entry = m_rebindActionKeyBoardList[m_rebindKeyBoardIndex];

        StartRebind(entry);
    }

    public void DecideControllerRebind()
    {
        RebindKeyEntry entry = null;

        if (m_rebindControllerIndex == -1) return;

        entry = m_rebindActionControllerList[m_rebindControllerIndex];

        StartRebind(entry);
    }


    [ContextMenu("Delete RebindSetting")]
    public void DeleteRebindSetting()
    {
        m_inputProvider.DeleteRebind();
    }

    private void UpdateDisplay(RebindKeyEntry entry)
    {
        entry.UpdateKeyText(
            entry.m_action.GetBindingDisplayString(entry.m_bindingIndex)
            );
    }

    //InputAction action, int bindingIndex
    private void StartRebind(RebindKeyEntry entry)
    {
        if (m_rebindingOperation != null) return;

        //リバインド開始
        m_inputProvider.UIDisable();

        //Debug.Log(
        //    $"Action: {entry.m_action.name}\n" +
        //    $"Index: {entry.m_bindingIndex}\n" +
        //    $"Path: {entry.m_action.bindings[entry.m_bindingIndex].path}\n" +
        //    $"EffectivePath: {entry.m_action.bindings[entry.m_bindingIndex].effectivePath}"
        //);

        string keyMatchPath = "<Keyboard>";
        string keyExc = "<Gamepad>";

        if (entry.m_deviceType == InputDeviceType.Controller)
        {
            keyMatchPath = "<Gamepad>";
            keyExc = "<Keyboard>";
        }

        Debug.Log($"{keyMatchPath} {keyExc}");

        m_somethingInputGuidePanel.SetActive(true);

        entry.m_action.Disable();

        m_rebindingOperation = entry.m_action.PerformInteractiveRebinding(entry.m_bindingIndex)
            .WithControlsHavingToMatchPath(keyMatchPath)//キーボード以外の入力除外
            .WithControlsExcluding(keyExc)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                //Debug.Log($"Selected Control: {operation.selectedControl.path}");
                operation.Dispose();
                m_rebindingOperation = null;
                entry.m_action.Enable();
                m_inputProvider.SaveRebind();
                //リバインド終了
                m_inputProvider.UIEnable();
                UpdateDisplay(entry);
                m_somethingInputGuidePanel.SetActive(false);

            })
            .OnCancel(operation =>
            {
                operation.Dispose();
                m_rebindingOperation = null;
                //リバインド終了
                m_inputProvider.UIEnable();
                entry.m_action.Enable();
                m_somethingInputGuidePanel.SetActive(false);

            });

        m_rebindingOperation.Start();
    }

    //private void StartControllerRebind(RebindControllerEntry entry)
    //{
    //    if(m_rebindingOperation != null) return;
    //}

    private void OnDestroy()
    {
        m_rebindingOperation?.Dispose();
    }

    private void OnEnable()
    {
        InputDeviceState.m_onDeviceChange += OnDeviceChange;
    }

    private void OnDisable()
    {
        InputDeviceState.m_onDeviceChange -= OnDeviceChange;
    }

    private void OnDeviceChange(InputDeviceType deviceType)
    {
        switch (deviceType)
        {
            case InputDeviceType.Keyboard:
                // キーボード設定を有効化
                break;

            case InputDeviceType.Controller:
                // コントローラー設定を有効化
                break;
        }
    }
}
