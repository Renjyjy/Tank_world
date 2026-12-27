using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEnemyTank : MonoBehaviour
{
    [Header("敌人移动设置")]
    [SerializeField] private float speed = 5f;

    [Header("炮塔引用")]
    [SerializeField] private Transform turretRotate;

    [Header("检测与锁定")]
    [SerializeField] private Transform player;            // 玩家坦克根节点（也可用 Tag 自动查找）
    [SerializeField] private float detectionRange = 6f;  // 检测范围
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float aimAngleThreshold = 3f; // 炮塔与目标夹角小于这个角度才算对准

    [Header("未锁定时炮塔行为")]
    [SerializeField] private bool idleRotate = true;     // 没锁定时是否原地旋转
    [SerializeField] private float idleTurnSpeed = 90f;

    [Header("炮管设置")]
    [SerializeField] private Transform barrelRotate;

    [Header("子弹设置")]
    [SerializeField] private GameObject fixedBulletPrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float fireCooldown = 2f;      //开火冷却时间

    private bool isLocked = false;   //是否锁定主角
    private float nextFireTime = 0f;   //下次开火时间

    private float nextFlipTime;            //下次反向的时间
    private float orientation = 1f;

    // Start is called before the first frame update
    void Start()
    {
        if(player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //======================1.坦克移动======================
        transform.Translate(Vector3.right * orientation * speed * Time.deltaTime, Space.Self);

        //======================2.炮塔旋转锁敌=================
        if (turretRotate == null) return;

        // (1). 判断玩家是否在范围内
        bool playerInRange = false;
        if (player != null)
        {
            
            float dist = Vector3.Distance(player.position, turretRotate.position);
            playerInRange = dist <= detectionRange;
        }

        isLocked = playerInRange;

        // (2). 锁定时：炮塔平滑转向玩家
        if (isLocked)
        {
            Vector3 dir = player.position - turretRotate.position;
            dir.y = 0f;
            if (Vector3.Magnitude(dir) > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                turretRotate.rotation = Quaternion.RotateTowards(
                    turretRotate.rotation,
                    targetRot,
                    turnSpeed * Time.deltaTime);

                float angleToTarget = Quaternion.Angle(turretRotate.rotation, targetRot);

                //=====================3.开火======================
                if (Time.time >= nextFireTime && angleToTarget <= aimAngleThreshold)
                {
                    FixedFire();
                    nextFireTime = Time.time + fireCooldown;
                }
            }

            
        }
        // (3). 未锁定时：炮塔按原方式原地旋转
        else if (idleRotate)
        {
            turretRotate.Rotate(Vector3.up, idleTurnSpeed * Time.deltaTime, Space.Self);
        }
    }

    
    private void FixedFire()
    {
        if (fixedBulletPrefab == null || muzzlePoint == null || barrelRotate == null)
        {
            Debug.LogWarning("[FixedTank]里固定炮弹预制体没有拖入");
            return;
        }

        Vector3 spawnPos = muzzlePoint.position + muzzlePoint.forward * 0.2f;
        Quaternion spawnRot = barrelRotate.rotation;

        Instantiate(fixedBulletPrefab, spawnPos, spawnRot);

        //if (MusicManager.Instance != null)
        //    MusicManager.Instance.PlayEnemyCannon();

    }



    private void OnCollisionEnter(Collision collision)
    {


        Collider cube = collision.gameObject.GetComponentInChildren<Collider>();
        if (cube != null)
        {

            if (Time.time < nextFlipTime) return;   // 关键：同一帧/短时间只算一次

            nextFlipTime = Time.time + 0.15f;
            GameObject obj = cube.gameObject;
            if (obj.name.Contains("FixedBullet") || obj.name.Contains("Bullet"))
            {

                return;
            }
            orientation = -orientation;

        }


    }
}
