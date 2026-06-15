using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Health _health;
    [SerializeField] private float _smoothSpeed = 10f;

    private Coroutine _drainCoroutine;

    private void OnEnable()
    {
        _health.Changed += OnHealthChanged;

        _slider.maxValue = _health.Max;
        _slider.value = _health.Current;
    }

    private void OnDisable()
    {
        _health.Changed -= OnHealthChanged;
    }

    private void OnHealthChanged(float current, float max)
    {
        _slider.maxValue = max;

        if (_drainCoroutine != null)
        {
            StopCoroutine(_drainCoroutine);
        }

        _drainCoroutine = StartCoroutine(SmoothUpdateValue(current));
    }

    private IEnumerator SmoothUpdateValue(float targetValue)
    {
        while (Mathf.Abs(_slider.value - targetValue) > 0.01f)
        {
            _slider.value = Mathf.Lerp(_slider.value, targetValue, _smoothSpeed * Time.deltaTime);
            yield return null;
        }

        _slider.value = targetValue;
    }
}