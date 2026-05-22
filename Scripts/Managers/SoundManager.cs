using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] private AudioSource bgmPlayer;
    [SerializeField] private AudioSource[] sfxPlayers;
    private int currentChannel = 0;
    private int maxChannels = 15;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
            InitSoundChannels();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void InitSoundChannels()
    {
        sfxPlayers = new AudioSource[maxChannels];

        for (int i = 0; i < maxChannels; i++)
        {
            GameObject channelObj = new GameObject($"SFXChannel_{i}");
            channelObj.transform.SetParent(transform);
            sfxPlayers[i] = channelObj.AddComponent<AudioSource>();

            // 2D 사운드 기본 세팅
            sfxPlayers[i].playOnAwake = false;
            sfxPlayers[i].spatialBlend = 0f; // 0이 2D 사운드
        }
    }
    public void PlayBGM(AudioClip bgmClip, float volume = 0.3f)
    {
        if (bgmClip == null) return;
        
        if (bgmPlayer.clip == bgmClip) return;

        bgmPlayer.clip = bgmClip;
        bgmPlayer.volume = volume;
        bgmPlayer.Play();
    }
    public void PlayBGM(string clipName, float volume = 0.3f)
    {
        AudioClip audioClip = Managers.Resource.Load<AudioClip>(clipName);
        PlayBGM(audioClip, volume);
    }
    public void PlaySFX(String clipName, float volume = 0.3f, double duration = 0)
    {
        AudioClip audioClip = Managers.Resource.Load<AudioClip>(clipName);
        sfxPlayers[currentChannel].Stop(); 
        sfxPlayers[currentChannel].clip = audioClip;
        sfxPlayers[currentChannel].Play();
        sfxPlayers[currentChannel].volume = volume;

        if (duration > 0)
        {
            double stopTime = AudioSettings.dspTime + duration;
            sfxPlayers[currentChannel].SetScheduledEndTime(stopTime);
        }
        currentChannel = (currentChannel + 1) % sfxPlayers.Length;
    }
}
