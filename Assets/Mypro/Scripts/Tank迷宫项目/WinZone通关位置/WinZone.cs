using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinZone : MonoBehaviour
{
    [Header("玩家引用（留空则按 Tag 查找")]
    [SerializeField] private Transform player;

    [Header("触发范围")]
    [SerializeField] private float winRadius = 1f;

    [Header("放大缩小动画")]
    [SerializeField] private float pulseAmplitude = 0.25f;   //缩放幅度：0.25表示在 75% ~ 125%之间变化
    [SerializeField] private float pulseSpeed = 3f;          //缩放速度

    private bool triggered = false;          //是否触发
    private Vector3 originalScale;        //记录初始缩放

    // Start is called before the first frame update
    void Start()
    {
        originalScale = transform.localScale;       //保存初始大小

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // ===== 1. 循环放大缩小 =====
        // Sin 的值在 -1 ~ 1 之间循环，乘上幅度后加到 1 上，得到平滑的缩放系数
        float scaleFactor = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmplitude;
        transform.localScale = originalScale * scaleFactor;

        // ===== 2. 通关距离检测 =====
        if (triggered || player == null || GameManager.Instance == null) return;

        //只看水平距离，避免高度差影响
        Vector3 diff = player.position - transform.position;
        diff.y = 0f;

        if (diff.magnitude <= winRadius)
        {
            triggered = true;
            GameManager.Instance.WinGame();
        }

    }

    // 在编辑器里画出范围，方便布置终点
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, winRadius);
    }
}
