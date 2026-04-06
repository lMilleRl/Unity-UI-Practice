using System;
using UnityEngine;

public class Bar
{
    private float _minValue = 0f;
    private float _maxValue;
    private float _currentValue;

    public Bar(float maxValue)
    {
        MaxValue = maxValue;
        CurrentValue = MaxValue;
    }

    public Bar(float maxValue, float currentValue) : this(maxValue)
    {
        CurrentValue = currentValue;
    }

    public event Action OnValueChange;

    public float MinValue => _minValue;
    
    public float MaxValue
    {
        get => _maxValue;
        private set { _maxValue = Mathf.Max(value, _minValue); }
    }

    public float CurrentValue
    {
        get => _currentValue;
        private set
        {
            _currentValue = Mathf.Clamp(value, _minValue, _maxValue);
            OnValueChange?.Invoke();
        }
    }

    public void IncreaseBy(float value)
    {
        CurrentValue += value;
    }

    public void DecreaseBy(float value)
    {
        CurrentValue -= value;
    }
}