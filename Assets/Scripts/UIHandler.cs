using Assets.Scripts;
using System;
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
    [SerializeField] private Counter counter;
    [SerializeField] private Ads ads;

    public Counter Counter {  get { return counter; } }
    public Slider ScoreSlider { get { return scoreSlider; } }

    public Action OnStartTimer;

    private int score;

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        restartButton.onClick.AddListener(Restart);
        counter.OnSetScore += SetScoreGame;
        ads.OnAdComplete += RestartGameProcess;
        ads.OnAdLoadFail += RestartGameProcess;
    }


    private void OnDisable()
    {
        counter.OnSetScore -= SetScoreGame;
        ads.OnAdComplete -= RestartGameProcess;
        ads.OnAdLoadFail -= RestartGameProcess;
    }
    private void Start()
    {
        if (StartData.Instance.isStart)
        {
            SetVisiblityPlay(false);
            OnStartTimer?.Invoke();
        }
    }
    private void Play()
    {        
        SetVisiblityPlay(false);
        SetVisibilityScore(true);
        StartData.Instance.isStart = true;
        OnStartTimer?.Invoke();
    }
    private void Restart()
    {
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
        SetScoreMenu(counter.Score);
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
        score += value;
        scoreTextGame.text = score.ToString();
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
