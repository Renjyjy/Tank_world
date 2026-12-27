using System.Collections.Generic;
using UnityEngine;

public class FragmentExplosion : MonoBehaviour
{
    //public static FragmentExplosion Instance;

    [Header("爆炸参数")]
    [SerializeField] private float explosionRadius = 1f;   // 爆炸半径
    [SerializeField] private float explosionForce = 5f;  // 爆炸力度
    [SerializeField] private float upwardsModifier = 1.5f; // 向上抬起的偏移，让物体炸飞而不是纯水平推开
    [SerializeField] private LayerMask hitLayers = ~0;     // 检测哪些层（~0 表示全部）

    private float number = 0f;
    /// <summary>在指定世界坐标产生一次爆炸</summary>
    public void Explode(Vector3 explosionPosition)
    {
        // 1. 找出半径内所有碰撞体
        Collider[] colliders = Physics.OverlapSphere(explosionPosition, explosionRadius, hitLayers);

        // 2. 防止同一个复合刚体（比如坦克多个子碰撞体）被重复施加多次力
        HashSet<Rigidbody> affectedBodies = new HashSet<Rigidbody>();

        foreach (Collider col in colliders)
        {
            // 用 attachedRigidbody 能正确拿到复合碰撞体所属的根刚体
            Rigidbody rb = col.attachedRigidbody;

            if (rb == null) continue;       // 没有刚体（静态物体）不会被炸飞
            if (rb.isKinematic) continue;   // 运动学刚体不受爆炸力
            if (!affectedBodies.Add(rb)) continue; // 已经炸过这个刚体了，跳过

            // 3. 施加爆炸力
            rb.AddExplosionForce(
                explosionForce,
                explosionPosition,
                explosionRadius,
                upwardsModifier,
                ForceMode.Impulse   // 瞬间冲量，适合爆炸
            );
        }
    }

    // 测试用：按空格在当前物体位置爆炸
    private void Update()
    {
        if (number == 0)
        {
            Explode(transform.position);
            number++;
        }

    }

    // 场景里显示爆炸范围
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}