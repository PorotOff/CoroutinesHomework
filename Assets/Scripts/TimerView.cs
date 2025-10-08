using TMPro;
using UnityEngine;

[RequireComponent(typeof(Timer))]
[RequireComponent(typeof(TMP_Text))]
public class TimerView : MonoBehaviour
{
    private Timer _timer;
    private TMP_Text _text;

    private void Awake()
    {
        _timer = GetComponent<Timer>();
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
        => _timer.Updated += UpdateText;

    private void OnDisable()
        => _timer.Updated -= UpdateText;

    private void UpdateText()
        => _text.text = $"{_timer.ElapsedTime}";
}