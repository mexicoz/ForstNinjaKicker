using Assets.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button playButton;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private TMP_Text scoreTextGame;
    [SerializeField] private TMP_Text scoreTextMenu;
    [SerializeField] private Slider scoreSlider;
    public Counter Counter {  get; private set; }
    public Ads ads { get; private set; }    
    public Slider ScoreSlider { get { return scoreSlider; } }    
    public void SetCounter(Counter counter)
    {
        Counter = counter;
        Counter.OnSetScore += SetScoreGame;
    }
    public void SetAds(Ads ads)
    {
        this.ads = ads;
        ads.OnAdComplete += RestartGameProcess;
        ads.OnAdLoadFail += RestartGameProcess;
    }

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        restartButton.onClick.AddListener(Restart);
    }


    private void OnDisable()
    {
        Counter.OnSetScore -= SetScoreGame;
        ads.OnAdComplete -= RestartGameProcess;
        ads.OnAdLoadFail -= RestartGameProcess;
    }
    private void Start()
    {
        if (StartData.Instance.isStart)
        {
            SetVisiblityPlay(false);            
        }
    }
    private void Play()
    {
        SoundHandler.Instance.PlayClick();
        SetVisiblityPlay(false);
        SetVisibilityScore(true);
        StartData.Instance.isStart = true;
    }
    private void Restart()
    {
        SoundHandler.Instance.PlayClick();
        ads.ShowAd();        
        
        ads.LoadAd();
    }
    private void RestartGameProcess()
    {
        SceneManager.LoadScene("Game");
    }
    public void SetVisibilityDefeat()
    {
        defeatPanel.SetActive(true);
        SetVisibilityScore(false);
        SetScoreMenu(Counter.Score);
    }
    public void SetVisiblityPlay(bool value)
    {
        playPanel.SetActive(value);
        SetVisibilityScore(!value);
    }
    public void SetVisibilityScore(bool value)
    {
        hudPanel.SetActive(value);
    }
    public void SetScoreGame(int value)
    {        
        scoreTextGame.text = value.ToString();
    }
    public void SetScoreMenu(int value)
    {
        scoreTextMenu.text = value.ToString();
    }
    public void SetSliderValue(float value)
    {
        scoreSlider.value += value;
    }
}
