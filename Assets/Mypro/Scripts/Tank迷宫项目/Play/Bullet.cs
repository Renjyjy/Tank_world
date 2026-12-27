using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("子弹参数")]
    [SerializeField] private float speed = 30f;      //飞行速度（米/秒）
    [SerializeField] private float lifeTime = 3f;    //存活时间（秒），超时自动销毁
    [SerializeField] private float damage = 50f;      // 每发子弹伤害
    [SerializeField] private bool useGravity = false;

    private Rigidbody rb;

    private bool hasHit = false;    //防止一帧多次扣血
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = useGravity;
          
        // 发射：给刚体一个初速度
        rb.velocity = transform.forward * speed;
        // 到时间自动销毁，避免子弹飞太远永远不消失
        Destroy(gameObject, lifeTime);
    }

    // 可选：碰到东西就消失（需要子弹带 Collider，且对方也有 Collider）
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;       //已命中过直接返回

        // 1. 撞到坦克：忽略（不销毁子弹，让它穿过去，避免自碰撞问题）
        if (collision.gameObject.GetComponentInParent<TankMazeController>() != null)
        {
            return;
        }

        // 2. 撞到可破坏立方体：通知它被击中
        
        //可破坏的墙
        WallDestroySelfOnHit wall = collision.gameObject.GetComponentInParent<WallDestroySelfOnHit>();
        if(wall != null)
        {
            wall.OnHit();
        }
        BloodBagDropped blo = collision.gameObject.GetComponentInParent<BloodBagDropped>();
        if (blo != null)
        {
            blo.OnHit();
        }
        // 3. 撞到敌人坦克
        EnemyHealth enemyHealth = collision.gameObject.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        // 4. 命中音（每发子弹只走到这里一次）
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayBulletHit();

        // 5. 子弹销毁
        hasHit = true;
        Destroy(gameObject);
    }
}
