using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoginMenuUI : MonoBehaviour
{
    [Header("主菜单按钮")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("游戏设置面板")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("排行榜面板")]
    [SerializeField] private Button leaderboardButton;      // 右上角“排行榜”按钮
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private Button leaderboardCloseButton;

    [Header("排行榜动态行")]
    [SerializeField] private Transform rowsContainer;       //行容器
    [SerializeField] private LeaderboardRowUI rowPrefab;    //Row 预设体
    [SerializeField] private int maxDisplayRows = 10;       //至少显示多少行（不足补“虚位以待”）

    [Header("场景名称")]
    [SerializeField] private string gameSceneName = "TankMaze";


    private const string MusicVolumeKey = "MusicVolume";     //音乐音量键
    private const string SfxVolumeKey = "SfxVolume";         //音效音量键

    private readonly List<LeaderboardRowUI> spawnedRows = new List<LeaderboardRowUI>();


    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;       //光标锁定状态
        Cursor.visible = true;                   //可见性
        Time.timeScale = 1f;

        // 1. 直接执行：立刻把面板隐藏
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);

        // 2. 登记回调：不执行里面的隐藏代码，只是把“以后点我要做什么”记下来
        if (startButton != null) startButton.onClick.AddListener(OnStartClicked);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettingsClicked);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);

        if (settingsCloseButton != null)
            settingsCloseButton.onClick.AddListener(OnSettingsCloseClicked);
        //AddListener(...) 的意思是：现在只登记规则，不执行里面的代码
        //括号里的() => settingsPanel.SetActive(false) 是等玩家以后点这个关闭按钮时才会执行

        if (leaderboardButton != null)
            leaderboardButton.onClick.AddListener(OnLeaderboardClicked);

        if (leaderboardCloseButton != null)
            leaderboardCloseButton.onClick.AddListener(OnLeaderboardCloseClicked);

        InitVolumeSettings();
    }

    private void OnStartClicked()
    {
        PlayClick();
        SceneManager.LoadScene(gameSceneName);
    }

    private void OnSettingsClicked()
    {
        PlayClick();
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    private void OnSettingsCloseClicked()
    {
        PlayClick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void OnQuitClicked()
    {
        PlayClick();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnLeaderboardClicked()
    {
        PlayClick();
        RefreshLeaderboard();         //刷新排行榜
        if (leaderboardPanel != null) leaderboardPanel.SetActive(true);
    }

    private void OnLeaderboardCloseClicked()
    {
        PlayClick();
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
    }

    //统一播点击音
    private void PlayClick()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();
    }

    // ================= 动态生成排榜行 =================
    private void RefreshLeaderboard()
    {
        if (rowsContainer == null || rowPrefab == null) return;

        // 1.清空旧行
        ClearRows();

        List<LeaderboardEntry> entries = LeaderboardStorage.GetEntries();
        int entryCount = entries != null ? entries.Count : 0;

        // 最多只显示 maxDisplayRows（默认 10）行
        int displayCount = Mathf.Min(maxDisplayRows, Mathf.Max(entryCount, maxDisplayRows));
        // 上面等价于固定 10 行：不足 10 行补空位，超过 10 行只显示前 10 行

        Color[] topColors =
        {
            new Color(0.85f, 0.15f, 0.15f), // 第1名红
            new Color(0.85f, 0.65f, 0.10f), // 第2名金黄
            new Color(0.15f, 0.65f, 0.20f)  // 第3名绿
        };
        Color normalColor = Color.black;

        for (int i = 0; i < displayCount; i++)
        {
            LeaderboardRowUI row = Instantiate(rowPrefab, rowsContainer);
            spawnedRows.Add(row);

            if (i < entryCount)
            {
                LeaderboardEntry e = entries[i];
                Color color = i < 3 ? topColors[i] : normalColor;
                string timeStr = LeaderboardStorage.FormatTime(e.clearTime);

                row.SetData(i + 1, e.playerName, e.score, timeStr, color);
            }
            else
            {
                row.SetEmpty(i + 1);
            }
        }
    }

    private void ClearRows()
    {
        for (int i = 0; i < spawnedRows.Count; i++)
        {
            if (spawnedRows[i] != null)
            {
                spawnedRows[i].gameObject.SetActive(false);      // 先隐藏，避免同帧布局闪烁
                Destroy(spawnedRows[i].gameObject);
            }
        }
        spawnedRows.Clear();
    }

    // ================= 音量设置 =================
    private void InitVolumeSettings()                 //初始化音量设置
    {
        float musicVol = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfxVol = PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f);

        // SetValueWithoutNotify：先摆好滑块位置，但不要触发一次回调
        if (musicSlider != null)
        {
            musicSlider.value = musicVol;
            musicSlider.onValueChanged.AddListener(OnMusicChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVol;
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        }

        if (MusicManager.Instance == null) return;

        MusicManager.Instance.musicVolume = musicVol;
        MusicManager.Instance.sfxVolume = sfxVol;
        MusicManager.Instance.ApplyVolume();
    }

    private void OnMusicChanged(float value)
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        PlayerPrefs.Save();
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.musicVolume = value;
            MusicManager.Instance.ApplyVolume();
        }
    }

    private void OnSfxChanged(float value)
    {
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        PlayerPrefs.Save();
        if (MusicManager.Instance != null)
            MusicManager.Instance.sfxVolume = value;
    }
}
