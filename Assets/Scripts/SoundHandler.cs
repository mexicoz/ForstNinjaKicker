using UnityEngine;

public class SoundHandler : MonoBehaviour
{
    [SerializeField] private AudioSource globalSource;
    [SerializeField] private AudioSource localSource;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip kick;
    [SerializeField] private AudioClip dead;
    [SerializeField] private AudioClip music;

    public static SoundHandler Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            return;
        }
        Destroy(this.gameObject);
    }
    public void PlayClick()
    {
        localSource.clip = click;
        localSource.Play();
    }
    public void PlayKick()
    {
        localSource.clip = kick;
        localSource.Play();
    }    
    public void PlayDead()
    {
        localSource.clip = dead;
        localSource.Play();
    }
}
