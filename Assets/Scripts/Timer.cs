using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private InputHandler _inputHandler;

    [SerializeField] private float _interval = 0.5f;
    private Coroutine _timerRoutine;
    private bool _isCounting = false;

    public event Action Updated;
    public float ElapsedTime { get; private set; }

    void OnEnable()
        => _inputHandler.ChangingTimerState += ChangeState;

    void OnDisable()
        => _inputHandler.ChangingTimerState -= ChangeState;

    private void ChangeState()
    {
        if (_isCounting)
        {
            StopCount();
            _isCounting = false;
        }
        else
        {
            StartCount();
            _isCounting = true;
        }
    }

    private void StartCount()
    {
        StopCount();
        _timerRoutine = StartCoroutine(Count());
    }

    private void StopCount()
    {
        if (_timerRoutine != null)
            StopCoroutine(_timerRoutine);
    }

    private IEnumerator Count()
    {
        WaitForSecondsRealtime wait = new WaitForSecondsRealtime(_interval);
        bool isCount = true;

        while (isCount)
        {
            yield return wait;
            ElapsedTime++;
            Updated?.Invoke();
        }
    }
}