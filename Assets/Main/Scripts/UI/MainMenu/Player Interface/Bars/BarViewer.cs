using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BarViewer : MonoBehaviour
{
    [SerializeField] private GameObject _barContainer;
    [SerializeField] private Slider _displayedBar;
    
    [Range(0f, float.MaxValue)] [SerializeField] private float _valueTransitionDuration;
    
    private Bar _barToView;

    private bool _isInit;
    
    private void OnEnable()
    {
        Init();
        _barToView.OnValueChange += ShowValue;
    }

    private void OnDisable()
    {
        _barToView.OnValueChange -= ShowValue;
    }
    
    private void Start()
    {
        Init();
    }

    private void Init()
    {
        if (_isInit) return;

        _barToView = _barContainer.GetComponent<IBarProvider>().OwnBar;
        
        _displayedBar.maxValue = _barToView.MaxValue;
        _displayedBar.minValue = _barToView.MinValue;
        _displayedBar.value = _barToView.CurrentValue;
        
        _isInit = true;
    }

    private void ShowValue()
    {
        _displayedBar.DOKill();
        _displayedBar.DOValue(_barToView.CurrentValue, _valueTransitionDuration);
    }
}
