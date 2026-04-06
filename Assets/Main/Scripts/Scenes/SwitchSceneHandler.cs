using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchSceneHandler : MonoBehaviour
{
    [SerializeField] private string _sceneToSwitchName;

    public void SwitchToScene()
    {
        SceneManager.LoadScene(_sceneToSwitchName);
    }
}
