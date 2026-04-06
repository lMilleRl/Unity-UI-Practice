using UnityEngine;

public class PanelSwitchHandler : MonoBehaviour
{
    [SerializeField] private Panel _toPanel;
    [SerializeField] private Panel _panel;

    private bool _isSwitchingComplete;

    private void Start()
    {
        _isSwitchingComplete = true;
        _panel.Init();
        _toPanel.Init();
    }

    public void SwitchPanel()
    {
        if (_panel.gameObject.activeSelf && _isSwitchingComplete)
        {
            _panel.StartAnimSwitchActivity(false);
            var fadingAnim = _panel.CurrentSequence;

            fadingAnim.onComplete = DisableCurrentPanel;
            fadingAnim.onComplete += StartOtherPanelAppearanceAnim;
            
            _isSwitchingComplete = false;
        }
    }

    private void DisableCurrentPanel()
    {
        _panel.gameObject.SetActive(false);
    }
    
    private void StartOtherPanelAppearanceAnim()
    {
        _toPanel.gameObject.SetActive(true);
        _toPanel.StartAnimSwitchActivity(true);
        var appearanceAnim = _toPanel.CurrentSequence;

        appearanceAnim.onComplete = () => _isSwitchingComplete = true;
    }
}
