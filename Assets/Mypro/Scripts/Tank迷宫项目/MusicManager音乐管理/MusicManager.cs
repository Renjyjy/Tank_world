using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private AudioSource bgmSource;      //背景音乐源
    [SerializeField] private AudioSource sfxSource;      // 2D 通用音效源

    [SerializeField] private AudioClip battleBgm;       //循环 BGM   战斗背景音
    [SerializeField] private AudioClip uiClickClip;     //UI 点击音
    [SerializeField] private AudioClip winClip;         // 获胜音
    [SerializeField] private AudioClip loseClip;        // 失败音
    [SerializeField] private AudioClip explosionClip;   // 爆炸音
    [SerializeField] private AudioClip cannonClip;       // 开炮声（玩家和敌人共用）

    [Range(0f, 1f)] public float musicVolume = 0.8f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);          // 防止重复
            return;
        }
        Instance = this;
        AudioListener.volume = 1f;      //全局音量固定 1，音量只由下面两路控制
        DontDestroyOnLoad(gameObject);

        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.8f);
        ApplyVolume();

        if (bgmSource != null && battleBgm != null)
        {
            bgmSource.clip = battleBgm;
            bgmSource.loop = true;
            bgmSource.Play();
        }
        
    }

    public void ApplyVolume()
    {
        if (bgmSource != null) bgmSource.volume = musicVolume;
    }

    // 统一播放音效的入口
    public void PlaySfx(AudioClip clip, float scale = 1f)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip, sfxVolume * scale);
    }

    public void PlayClick()
    {
        PlaySfx(uiClickClip);
    }

    public void PlayWin()
    {
        PlaySfx(winClip, 2f);
    }
    public void PlayLose()
    {
        PlaySfx(loseClip);
    }
    public void PlayExplosion()
    {
        PlaySfx(explosionClip);
    }

    public void PlayCannon()
    {
        PlaySfx(cannonClip, 1f);             // 玩家开炮
    }

    //public void PlayEnemyCannon()
    //{
    //    PlaySfx(cannonClip, 0.5f);           // 敌人开炮：同一个音，音量压低区分
    //}

    public void PlayBulletHit()
    {
        PlaySfx(explosionClip, 0.25f);       // 子弹命中：暂时复用爆炸音，音量很小
    }
}
