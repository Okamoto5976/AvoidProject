using UnityEngine;
using UnityEngine.InputSystem;
using System;

public static class InputDeviceState
{
    public static event Action<InputDeviceType> m_onDeviceChange;
    public static InputDeviceType CurrentDevice { get; private set; }
    public static ControllerType CurrentController { get; private set; }

    public static void SetDevice(InputDevice device)
    {
        InputDeviceType newDevice;

        if (device is Keyboard)
        {
            newDevice = InputDeviceType.Keyboard;
            CurrentController = ControllerType.None;
        }
        else if (device is Gamepad gamepad)
        {
            newDevice = InputDeviceType.Controller;
            CurrentController = GetControllerType(gamepad);
        }
        else
        {
            return;
        }

        if (CurrentDevice == newDevice) return;

        CurrentDevice = newDevice;
        m_onDeviceChange?.Invoke(CurrentDevice);
    }

    private static ControllerType GetControllerType(Gamepad gamepad)
    {
        string info = (
            gamepad.description.product + " " +
            gamepad.description.manufacturer
        ).ToLower();

        if (info.Contains("xbox"))
            return ControllerType.Xbox;

        if (info.Contains("playstation") ||
            info.Contains("dualshock") ||
            info.Contains("dualsense"))
            return ControllerType.PlayStation;

        if (info.Contains("nintendo") ||
            info.Contains("switch"))
            return ControllerType.Switch;

        return ControllerType.None;
    }

}
