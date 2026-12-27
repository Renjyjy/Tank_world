using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FixedTank : MonoBehaviour
{
    [Header("炮塔设置")]
    [SerializeField] private Transform turretRotate;
    [SerializeField] private float turnSpeed = 90f;

    [Header("炮管设置")]
    [SerializeField] private Transform barrelRotate;

    [Header("子弹设置")]
    [SerializeField] private GameObject fixedBulletPrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float fireCooldown = 2f;

    private float nextFireTime = 0f;

    // Update is called once per frame
    void Update()
    {
        //炮塔旋转
        if (turretRotate != null)
            turretRotate.Rotate(Vector3.up, turnSpeed * Time.deltaTime, Space.Self);

        //===========3.开火============
        if (Time.time >= nextFireTime)
        {
            FixedFire();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void FixedFire()
    {
        if (fixedBulletPrefab == null || muzzlePoint == null || barrelRotate == null)
        {
            Debug.LogWarning("[FixedTank]里固定炮弹预制体没有拖入");
            return;
        }

        Vector3 spawnPos = muzzlePoint.position + barrelRotate.forward * 0.2f;
        Quaternion spawnRot = barrelRotate.rotation;

        Instantiate(fixedBulletPrefab, spawnPos, spawnRot);

        //if (MusicManager.Instance != null)
        //    MusicManager.Instance.PlayEnemyCannon();

    }
}
