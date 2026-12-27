using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class TankMazeController : MonoBehaviour
{
    [Header("坦克移动设置")]
    [SerializeField] private float forwardSpeed = 5f;
    [SerializeField] private float backwardSpeed = 3f;

    [Header("车身转向设置")]
    [SerializeField] private float turnSpeed = 90f;

    [Header("炮台设置")]
    [SerializeField] private Transform turretRotate;

    [Header("炮管设置")]
    [SerializeField] private Transform barrelRotate;
    
    [Header("炮弹设置")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireCooldown = 0.2f;

    [Header("鼠标灵敏度")]
    [SerializeField] private float turretSensitivity = 400f;  //炮塔左右旋转灵敏度

    [Header("摄像机")]
    [SerializeField] private Transform cam;
    [SerializeField] private Vector3 camOffset = new Vector3(0, 6.27f, -5);     //相机相对坦克的偏移
    [SerializeField] private Vector3 lookOffset = new Vector3(0, 1.5f, 0);      //相机看向坦克上方一点
    //[SerializeField] private float distance = 5f;         // 相机到坦克的距离

    //[Header("相机初始视角（相对于目标位置）")]
    //[SerializeField] private float initialYaw = 0f;       // 初始水平角（180 = 相机在坦克后方）

    private Vector3 originalPos;          //坦克初始位置
    private float nextFireTime = 0f;           //下次允许开火时间

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    // Start is called before the first frame update
    void Start()
    {
        originalPos = new Vector3(-10.5f, 0.23f, -11.5f);
        transform.position = originalPos;
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //==========1.移动========
        //鼠标输入
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        ////前后移动
        //if (Mathf.Abs(moveInput) > 0.01f)
        //{
        //    float speed = moveInput > 0f ? forwardSpeed : backwardSpeed;
        //    transform.Translate(Vector3.forward * moveInput * speed * Time.deltaTime, Space.Self);
        //}
        ////车身转向
        //transform.Rotate(Vector3.up, turnInput * turnSpeed * Time.deltaTime, Space.Self);

        //==========2.鼠标控制===========
        //炮塔旋转
        float mouseX = Input.GetAxis("Mouse X");
        if (turretRotate != null)
        {
            turretRotate.Rotate(Vector3.up, mouseX * turretSensitivity * Time.deltaTime, Space.Self);
        }

        //===========3.开火============
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    // 物理移动：用刚体速度/旋转驱动，碰撞由物理引擎解算，不会再穿墙
    private void FixedUpdate()
    {
        if (rb == null) return;

        // 前后移动：只改水平速度，保留 Y 方向速度（重力）
        float speed = moveInput > 0f ? forwardSpeed : backwardSpeed;
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            Vector3 horizontal = transform.forward * (moveInput * speed);
            rb.velocity = new Vector3(horizontal.x, rb.velocity.y, horizontal.z);
        }
        else
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);   // 松键立即停，不滑行
        }

        // 车身转向：绕世界 Y 轴旋转
        if (Mathf.Abs(turnInput) > 0.01f)
        {
            Quaternion deltaRot = Quaternion.Euler(0f, turnInput * turnSpeed * Time.fixedDeltaTime, 0f);
            rb.MoveRotation(rb.rotation * deltaRot);
        }
        rb.angularVelocity = Vector3.zero;   // 防止撞墙后被物理转歪
    }

    private void LateUpdate()
    {
        if (cam != null && turretRotate != null)
        {
            //相机跟随在炮塔后方

            // 1. 获取车身的真实世界 Y 轴朝向
            float bodyYaw = transform.eulerAngles.y;
            // 2. 获取炮塔相对车身的局部 Y 轴朝向
            float turretLocalYaw = turretRotate.localEulerAngles.y;
            // 将 0~360 映射到 -180~180，防止角度跳变
            if (turretLocalYaw > 180) turretLocalYaw -= 360;

            // 3. 合成最终相机的旋转角 (车身 + 炮塔)
            float totalYaw = bodyYaw + turretLocalYaw;

            // 4. 计算相机偏移量
            Quaternion rot = Quaternion.Euler(0, totalYaw, 0);
            Vector3 offset = rot * camOffset;
            // 5. 设置相机位置（注意：基准点应该是车体中心 transform.position，不要用炮塔位置，否则会晃）
            cam.position = transform.position + offset;
            // 6. 相机看向坦克
            cam.LookAt(transform.position + lookOffset);

        }
    }
    private void Fire()
    {
        if (bulletPrefab == null || muzzlePoint == null)
        {
            Debug.LogWarning("[TankMazeController]炮弹预设体或炮口没有拖入");
            return;
        }

        Vector3 spawnPos = muzzlePoint.position + barrelRotate.forward * 0.2f;
        Quaternion spawnRot = barrelRotate.rotation;

        Instantiate(bulletPrefab, spawnPos, spawnRot);

        //真打出子弹才播炮声（放在判空之后）
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayCannon();
    }
}
