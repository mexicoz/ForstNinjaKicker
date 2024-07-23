using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject playPanel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button playButton;

    public Action OnRestart;

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        restartButton.onClick.AddListener(Restart);
    }
    private void Play()
    {        
        SetVisiblityPlay(false);
    }
    private void Restart()
    {
        SetVisibilityDefeat(false);
        OnRestart?.Invoke();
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
