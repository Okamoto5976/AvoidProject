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


    [SerializeField] private List<RebindControllerEntry> m_rebindActionControllerList;
    [SerializeField] private int m_controllerLeftLength;
    [SerializeField] private int m_controllerRightLength;
    private int m_rebindControllerIndex;

    [SerializeField] private GameObject m_somethingInputGuidePanel;

    private InputActionRebindingExtensions.RebindingOperation m_rebindingOperation;

    private InputProvider m_inputProvider;
    private InputSystem_Actions m_action;

    public void Initialize(InputProvider provider)
    {
        m_inputProvider = provider;
        m_action = m_inputProvider.InputActions;

        foreach(var entry in m_rebindActionKeyBoardList)
        {
            entry.m_action = m_action.asset.FindAction(entry.m_actionName);
            UpdateKeyDisplay(entry);

            RebindKeyEntry target = entry;

            entry.m_keyButton.onClick.AddListener(
                () => StartRebind(target)
                );
        }

        //foreach (var entry in m_rebindUIKeyList)
        //{
        //    entry.m_action = m_action.asset.FindAction(entry.m_actionName);
        //    UpdateKeyDisplay(entry);

        //    RebindKeyEntry target = entry;

        //    entry.m_keyButton.onClick.AddListener(
        //        () => StartRebind(target)
        //        );
        //}

        foreach(var entry in m_rebindActionControllerList)
        {
            entry.m_action = m_action.asset.FindAction(entry.m_actionName);
            UpdateControllerDisplay(entry);

            RebindControllerEntry target = entry;

            entry.m_keyButton.onClick.AddListener(
                () => StartControllerRebind(target)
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

        Debug.Log(m_rebindKeyBoardIndex);

        m_rebindActionKeyBoardList[oldIndex].m_button.SetAnim(false);

        m_rebindActionKeyBoardList[m_rebindKeyBoardIndex].m_button.SetAnim(true);
    }

    public void DecideRebind()
    {
        RebindKeyEntry entry = null;

        if (m_rebindKeyBoardIndex == -1) return;

        if(m_rebindKeyBoardIndex >= 10)
        {
            entry = m_rebindActionKeyBoardList[m_rebindKeyBoardIndex - 10];
        }
        else
        {
            entry = m_rebindActionKeyBoardList[m_rebindKeyBoardIndex];

        }

        StartRebind(entry);
    }


    [ContextMenu("Delete RebindSetting")]
    public void DeleteRebindSetting()
    {
        m_inputProvider.DeleteRebind();
    }

    private void UpdateKeyDisplay(RebindKeyEntry entry)
    {
        //Debug.LogWarning($"Entry Kind{entry.m_action}");

        entry.UpdateKeyText(
            entry.m_action.GetBindingDisplayString(entry.m_bindingIndex)
            );
    }

    private void UpdateControllerDisplay(RebindControllerEntry entry)
    {
        entry.UpdateKeyText(
            entry.m_action.GetBindingDisplayString(entry.m_bindingIndex)
            );
    }

    //InputAction action, int bindingIndex
    private void StartRebind(RebindKeyEntry entry)
    {
        if (m_rebindingOperation != null) return;

        m_somethingInputGuidePanel.SetActive(true);

        entry.m_action.Disable();

        m_rebindingOperation = entry.m_action.PerformInteractiveRebinding(entry.m_bindingIndex)
            .WithControlsHavingToMatchPath("<Keyboard>")//キーボード以外の入力除外
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                operation.Dispose();
                m_rebindingOperation = null;

                entry.m_action.Enable();

                m_inputProvider.SaveRebind();

                UpdateKeyDisplay(entry);
                m_somethingInputGuidePanel.SetActive(false);

            })
            .OnCancel(operation =>
            {
                operation.Dispose();
                m_rebindingOperation = null;

                entry.m_action.Enable();
                m_somethingInputGuidePanel.SetActive(false);

            });

        m_rebindingOperation.Start();
    }

    private void StartControllerRebind(RebindControllerEntry entry)
    {
        if(m_rebindingOperation != null) return;
    }

    private void OnDestroy()
    {
        m_rebindingOperation?.Dispose();
    }
}
