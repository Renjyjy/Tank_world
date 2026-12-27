using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lifebar : MonoBehaviour
{
    private void LateUpdate()
    {
        if (Camera.main != null)
        {
            // 血条永远保持和摄像机的旋转一致
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}
