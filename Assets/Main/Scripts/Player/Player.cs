using UnityEngine;

public class Player : MonoBehaviour, IBarProvider
{
    [Range(0f, float.MaxValue)] [SerializeField]
    private float _maxHP;

    private Bar _healthBar;

    private bool _isInit;

    public Bar OwnBar
    {
        get
        {
            Init();
            return _healthBar;
        }
    }

    private void OnEnable()
    {
        Init();
    }
    
    public void Start()
    {
        Init();
    }
    
    private void Init()
    {
        if (_isInit) return;
        
        _healthBar = new Bar(_maxHP);
        
        _isInit = true;
    }
    
    public void IncreaseHP()
    {
        _healthBar.IncreaseBy(10);
    }

    public void DecreaseHP()
    {
        _healthBar.DecreaseBy(10);
    }
}
