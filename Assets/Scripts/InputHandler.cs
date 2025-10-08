using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private int _changeTimerStateInputIndex = 0;

    public event Action ChangingTimerState;

    void Update()
    {
        if (Input.GetMouseButtonDown(_changeTimerStateInputIndex))
            ChangingTimerState?.Invoke();
    }
}