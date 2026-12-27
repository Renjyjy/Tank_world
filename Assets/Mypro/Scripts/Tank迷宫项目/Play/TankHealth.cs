using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TankHealth : MonoBehaviour
{
    [Header("生命值设置")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;                      //当前血量
    private bool isDead = false;        //防止一帧内多颗子弹触发多次死亡

    [Header("UI 关联")]
    public Slider healthSlider;          //如果用的是 Slider 血条
    public Image healthFillImage;        //如果用的时 Image 填充血条

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }


    //受到伤害
    public void TakeDamage(float damage)
    {
        if (isDead) return;             //死了就不再处理
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }

    }

    //回复血量(血包)
    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();
    }

    //更新 UI
    public void UpdateHealthUI()
    {
        float ratio = currentHealth / maxHealth;
        if (healthSlider != null) healthSlider.value = ratio;
        if (healthFillImage != null) healthFillImage.fillAmount = ratio;
    }
    

    //死亡逻辑
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("坦克被摧毁！");

        //爆炸 + 失败音
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayExplosion();
            MusicManager.Instance.PlayLose();
        }

        if (GameManager.Instance != null)
            GameManager.Instance.LoseGame();
        else
            Debug.LogWarning("场景中没有 GameManager，失败面板无法弹出");

        Destroy(gameObject);
    }
}
