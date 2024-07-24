using Assets.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button playButton;
    [SerializeField] private StartData startData;

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        restartButton.onClick.AddListener(Restart);
    }
    private void Start()
    {
        if (startData.isStart)
        {
            SetVisiblityPlay(false);
        }
    }
    private void Play()
    {        
        SetVisiblityPlay(false);
        startData.isStart = true;
    }
    private void Restart()
    {
        SceneManager.LoadScene("Game");
    }
    public void SetVisibilityDefeat(bool value)
    {
        defeatPanel.SetActive(value);
    }
    public void SetVisiblityPlay(bool value)
    {
        playPanel.SetActive(value);
    }
}
