using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("生命值设置")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;                      //当前血量

    [Header("UI 关联")]
    public Slider healthSlider;          //如果用的是 Slider 血条
    public Image healthFillImage;        //如果用的时 Image 填充血条

    [Header("计分")]
    [SerializeField] private int scoreOnDeath = 10;     //移动敌人坦克给 10 分

    [Header("大炮碎块")]
    [SerializeField] private GameObject fragmentPre;

    private bool isDeath = false;          //防止重复加分

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }


    //受到伤害
    public void TakeDamage(float damage)
    {
        if (isDeath) return;             //已经死了就不再处理

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        
        UpdateHealthUI();
        //Debug.Log($"敌人血量{currentHealth}");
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
        if (isDeath) return;
        isDeath = true;

        Debug.Log("敌人坦克被摧毁！");

        //爆炸音
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayExplosion();

        //给玩家加分（GameManager 可能还没生成，判空）
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(scoreOnDeath);

        Destroy(gameObject);

        GameObject frag = Instantiate(fragmentPre, transform.position, transform.rotation);
        Destroy(frag, 2f);
    }
}
