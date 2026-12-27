using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("顶部 UI")]
    [SerializeField] private Text timeText;             // 显示 "时间\nX秒"
    [SerializeField] private Text scoreText;            // 显示“得分\nX分”
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button QuitButton;

    [Header("游戏内设置面板")]
    [SerializeField] private GameObject settingsPanel;     //和登陆界面同一个设置面板
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private bool pauseWhileSettingsOpen = true;   //打开设置时暂停游戏

    [Header("通关面板")]
    [SerializeField] private GameObject victoryPanel;   //通关面板
    [SerializeField] private InputField nameInput;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Text hintText;

    [Header("失败面板")]
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Button defeatRestartButton;
    [SerializeField] private Button defeatQuitButton;

    [Header("场景与选项")]
    [SerializeField] private string loginSceneName = "LoginScenes";
    [SerializeField] private bool pauseTimeOnGameOver = false;    //是否 timeScale = 0 完全暂停


    private bool isGameOver = false;        //是否游戏结束
    private float elapsedTime = 0f;         //经过的时间

    private int score = 0;
    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        if (hintText != null) hintText.gameObject.SetActive(false);

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirmClick);      //AddListener()给事件动态注册一个监听回调

        if (defeatRestartButton != null)
            defeatRestartButton.onClick.AddListener(RestartGame);

        if (defeatQuitButton != null)
            defeatQuitButton.onClick.AddListener(BackToLogin);

        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);

        if (settingsCloseButton != null)
            settingsCloseButton.onClick.AddListener(CloseSettings);

        if (QuitButton != null)
            QuitButton.onClick.AddListener(BackToLogin);   //复用已有的返回登录

        InitVolumeSettings();        //初始化音量设置

    }

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;    //防止上次暂停残留
        elapsedTime = 0f;
        isGameOver = false;

        if (nameInput != null)
            nameInput.text = "";

        score = 0;

        UpdateTimeText();
    }

    private void Update()
    {

        if (isGameOver) return;

        elapsedTime += Time.deltaTime;
        UpdateTimeText();
    }

    private void UpdateTimeText()
    {
        if (timeText == null) return;

        int seconds = Mathf.FloorToInt(elapsedTime);          //向下取整     26.8743 取整  26
        timeText.text = $"时间\n{LeaderboardStorage.FormatTime(seconds)}";        //将时间秒变为几分几秒
    }

    /// <summary>加分（EnemyHealth 死亡时调用）</summary>
    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText == null) return;
        scoreText.text = $"得分\n{score}";
    }

    // ======== 顶部“设置”按钮 ========
    private void OpenSettings()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();

        if (settingsPanel == null) return;
        settingsPanel.SetActive(true);

        //游戏内鼠标没有锁定，直接可点；保险起见再解除一次
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseWhileSettingsOpen && !isGameOver)
            Time.timeScale = 0f;                 //暂停后 Time.deltaTime 为 0，顶部计时自然停
    }

    private void CloseSettings()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();

        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (!isGameOver)
            Time.timeScale = 1f;
    }

    // ======== 音量设置（和登录界面同一套 PlayerPrefs）========
    private void InitVolumeSettings()
    {
        float musicVol = PlayerPrefs.GetFloat(MusicVolumeKey, 0.8f);
        float sfxVol = PlayerPrefs.GetFloat(SfxVolumeKey, 0.8f);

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
            MusicManager.Instance.ApplyVolume();     // 让 bgmSource.volume 立刻生效
        }
    }

    private void OnSfxChanged(float value)
    {
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        PlayerPrefs.Save();

        if (MusicManager.Instance != null)
            MusicManager.Instance.sfxVolume = value;  // PlaySfx 下一次播放就会用新值
    }

    /// <summary>通关</summary>
    public void WinGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        UpdateTimeText();     //定格时间

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayWin();

        if (victoryPanel != null) victoryPanel.SetActive(true);
        FreezeGame();
    }

    /// <summary>游戏失败</summary>
    public void LoseGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        UpdateTimeText();   // 定格时间    也可不写

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayLose();

        if (defeatPanel != null) defeatPanel.SetActive(true);
        FreezeGame();
    }

    ///<summary>点击通关面板的 “确定” </summary>
    private void OnConfirmClick()
    {
        string playerName = nameInput != null ? nameInput.text.Trim() : "";         //Trim()作用是去掉开头和结尾的多余空格

        //不允许空名字
        if (string.IsNullOrEmpty(playerName))
        {
            if (hintText != null)
            {
                hintText.text = "用户名不能为空";
                hintText.gameObject.SetActive(true);
            }
            return;
        }

        if (hintText != null)
        {
            hintText.gameObject.SetActive(false);
        }

        int seconds = Mathf.FloorToInt(elapsedTime);

        LeaderboardStorage.Add(playerName, score, seconds);
        Debug.Log($"已记录排行榜：{playerName}，分数{score}，时间{LeaderboardStorage.FormatTime(seconds)}");

        if (confirmButton != null)
            confirmButton.interactable = false;       //确定按钮禁用，防止重复点击

        BackToLogin();

    }


    /// <summary>冻结玩家、敌人、子弹、物理</summary>
    private void FreezeGame()
    {
        // 1. 解锁鼠标，方便点击UI按钮     cursor光标
        Cursor.lockState = CursorLockMode.None;   //光标锁定状态
        Cursor.visible = true;      //光标是否可见

        // 2. 禁用玩家控制（移动、炮塔、开火、相机）
        TankMazeController playerCtrl = FindObjectOfType<TankMazeController>();
        if (playerCtrl != null) playerCtrl.enabled = false;               //是把组件失活，  playerCtrl.gameObject.SetActive(false)是把组件所在物体失活

        // 3. 禁用所有敌人脚本
        foreach (var e in FindObjectsOfType<MoveEnemyTank>()) e.enabled = false;
        foreach (var f in FindObjectsOfType<FixedTank>()) f.enabled = false;

        // 4. 清掉还在飞的子弹
        foreach (var b in FindObjectsOfType<FixedBullet>()) Destroy(b.gameObject);
        foreach (var d in FindObjectsOfType<Bullet>()) Destroy(d.gameObject);

        // 5. 清空物理速度，防止残留惯性滑动
        foreach ( var rb in FindObjectsOfType<Rigidbody>())
        {
            if (!rb.isKinematic)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // 6. 可选：完全暂停时间
        if (pauseTimeOnGameOver)
        {
            Time.timeScale = 0f;
        }

    }

    /// <summary>重新开始（绑定到 UI 按钮）</summary>
    public void RestartGame()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);    //获得当前场景的生成序列，之后打开当前场景
    }

    /// <summary>
    /// 返回登陆界面
    /// </summary>
    public void BackToLogin()
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayClick();

        Time.timeScale = 1f;
        SceneManager.LoadScene(loginSceneName);
    }

    ///<summary>退出游戏（绑定到 UI 按钮</summary>
    public void QuitGame()
    {
        Application.Quit();     //应用软件.退出
#if UNITY_EDITOR                                 //是预处理指令，只有在编辑器环境下才编译下面这行      发布出的 exe 就不需要这行代码
        UnityEditor.EditorApplication.isPlaying = false;
#endif

    }

}
