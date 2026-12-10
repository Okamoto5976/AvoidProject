using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputProvider
{
    private const string REBIND_KEY = "Player_Rebinds";

    private InputSystem_Actions m_action;

    public InputSystem_Actions InputActions => m_action;

    //Input Player
    private Vector2 m_inputMove;
    public event Action<Vector2> OnInputMove;
    public event Action<bool> OnInputSprint;
    public event Action OnInputAttack;
    public event Action OnInputAvoid;
    public event Action<bool> OnInputInteractHold;
    public event Action<bool> OnInputRecover;

    //Input UI
    public event Action OnInputMenu;
    public event Action<Vector2> OnNavigateMove;
    private Vector2 m_navigate;
    private bool m_submit;
    private bool m_cancel;
    private bool m_subAction;
    private bool m_detail;
    private bool m_left;
    private bool m_right;


    public InputProvider()
    {
        m_action = new InputSystem_Actions();

        LoadRebind();


        m_action.Player.Move.performed += OnMove;
        m_action.Player.Move.canceled += OnMove;
        m_action.Player.Interact.started += OnInteractHold;
        m_action.Player.Interact.canceled += OnInteractHold;
        m_action.Player.Sprint.performed += OnSprint;
        m_action.Player.Sprint.canceled += OnSprint;
        m_action.Player.Attack.performed += OnAttack;
        m_action.Player.Recover.started += OnRecoverHold;
        m_action.Player.Recover.canceled += OnRecoverHold;
        m_action.Player.Avoid.performed += OnAvoid;

        m_action.UI.Menu.performed += OnMenu;
        m_action.UI.Navigate.performed += OnNavigate;
        m_action.UI.Submit.performed += OnSubmit;
        m_action.UI.Cancel.performed += OnCancel;
        m_action.UI.SubAction.performed += OnSubAction;
        m_action.UI.Detail.performed += OnDetail;
        m_action.UI.Left.performed += OnLeft;
        m_action.UI.Right.performed += OnRight;

        foreach (var map in m_action.asset.actionMaps)
        {
            foreach (var action in map.actions)
            {
                action.performed += OnAnyInput;
                action.canceled += OnAnyInput;
            }
        }
    }
    public void PlayerEnable()
    {
        m_action.Player.Enable();
    }

    public void PlayerDisable()
    {
        m_action.Player.Disable();
    }

    //機能停止するとMenuを開けない
    //使用する側が制御する（入力を受け付けないように）
    public void UIEnable()
    {
        m_action.UI.Enable();
    }

    public void UIDisable()
    {
        m_action.UI.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        m_inputMove = context.ReadValue<Vector2>();

        OnInputMove?.Invoke(m_inputMove);
    }
    private void OnSprint(InputAction.CallbackContext context)
    {
        OnInputSprint?.Invoke(context.performed);
    }
    private void OnAttack(InputAction.CallbackContext context)
    {
        OnInputAttack?.Invoke();
    }
    private void OnAvoid(InputAction.CallbackContext context)
    {
        OnInputAvoid?.Invoke();
    }
    private void OnInteractHold(InputAction.CallbackContext context)
    {
        OnInputInteractHold?.Invoke(context.started);
    }
    private void OnRecoverHold(InputAction.CallbackContext context)
    {
        OnInputRecover?.Invoke(context.started);
    }   
    private void OnMenu(InputAction.CallbackContext context)
    {
        OnInputMenu?.Invoke();
    }
    private void OnNavigate(InputAction.CallbackContext context)
    {
        m_navigate = context.ReadValue<Vector2>();

        OnNavigateMove?.Invoke(m_navigate);
    }
    private void OnSubmit(InputAction.CallbackContext context) => m_submit = true;
    private void OnCancel(InputAction.CallbackContext context) => m_cancel = true;
    private void OnSubAction(InputAction.CallbackContext context) => m_subAction = true;
    private void OnDetail(InputAction.CallbackContext context) => m_detail = true;
    private void OnLeft(InputAction.CallbackContext context) => m_left = true;
    private void OnRight(InputAction.CallbackContext context) => m_right = true;
    private void OnAnyInput(InputAction.CallbackContext context)
    {
        InputDeviceState.SetDevice(context.control.device);
    }
    public bool IsSubmit
    {
        get
        {
            bool result = m_submit;
            m_submit = false;
            return result;
        }
    }
    public bool IsCancel
    {
        get
        {
            bool result = m_cancel;
            m_cancel = false;
            return result;
        }
    }
    public bool IsSubAction
    {
        get
        {
            bool result = m_subAction;
            m_subAction = false;
            return result;
        }
    }
    public bool IsDetail
    { 
        get
        {
            bool result = m_detail;
            m_detail = false;
            return result;
        }
    }
    public bool IsLeft
    {
        get
        {
            bool result = m_left;
            m_left = false;
            return result;
        }
    }
    public bool IsRight
    {
        get
        {
            bool result = m_right;
            m_right = false;
            return result;
        }
    }

    public void SaveRebind()
    {
        string json = m_action.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(REBIND_KEY, json);
        PlayerPrefs.Save();
    }
    private void LoadRebind()
    {
        if (!PlayerPrefs.HasKey(REBIND_KEY)) return;
        string json = PlayerPrefs.GetString(REBIND_KEY);
        m_action.LoadBindingOverridesFromJson(json);
    }

    public void DeleteRebind()
    {
        PlayerPrefs.DeleteKey(REBIND_KEY);
        PlayerPrefs.Save();
    }
}
