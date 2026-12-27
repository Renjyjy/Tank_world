using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FixedBullet : MonoBehaviour
{
    [Header("子弹设置")]
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float damage = 25f;      // 每发子弹伤害
    [SerializeField] private bool useGravity = false;

    private Rigidbody rb;

    private bool hasHit = false;    //防止一帧多次扣血
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("[FixedBullet] 子弹预制体缺少 Rigidbody！");
            return;
        }

        rb.useGravity = useGravity;

        // 发射：给刚体一个初速度
        rb.velocity = transform.forward * speed;
        // 到时间自动销毁，避免子弹飞太远永远不消失
        Destroy(gameObject, lifeTime);
    }



    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;     //已命中过直接返回

        // 1. 撞到野怪坦克自己和其他野怪：忽略（不销毁子弹，让它穿过去，避免自碰撞问题）
        if (collision.gameObject.GetComponentInParent<FixedTank>() != null ||
            collision.gameObject.GetComponentInParent<MoveEnemyTank>() != null)
        {
            return;
        }

        TankHealth health = collision.gameObject.GetComponentInParent<TankHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        //if (MusicManager.Instance != null)
        //    MusicManager.Instance.PlayBulletHit();

        hasHit = true;      //标记已命中

        Destroy(gameObject);
    }

}
