using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _interval = 0.5f;
    private Coroutine _timerRoutine;
    private bool isCounting = false;

    public float ElapsedTime { get; private set; }
    public event Action Updated;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isCounting = !isCounting;

            if (isCounting)
                StartCount();
            else
                StopCount();
        }
    }

    public void StartCount()
        => _timerRoutine = StartCoroutine(Count());

    public void StopCount()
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