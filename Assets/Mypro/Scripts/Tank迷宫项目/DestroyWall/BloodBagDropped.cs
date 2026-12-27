using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodBagDropped : MonoBehaviour
{
    [Header("掉落道具")]
    [SerializeField] private GameObject bloodPrefab;


    public void OnHit()
    {
        Quaternion spawnRot = transform.rotation;

        Instantiate(bloodPrefab, transform.position, spawnRot);
    }
}
