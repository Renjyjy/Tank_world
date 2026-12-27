using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallDestroySelfOnHit : MonoBehaviour
{
    [Header("碎块特效")]
    [SerializeField] private GameObject fragmentPrefab;


    
    public void OnHit()
    {
        Vector3 point = transform.position;
        point.y -= 0.2f;
        Quaternion spawnRot = transform.rotation;
        Destroy(gameObject);
        
        GameObject fragment = Instantiate(fragmentPrefab, point, spawnRot);
        Destroy(fragment, 2f);
    }
}
